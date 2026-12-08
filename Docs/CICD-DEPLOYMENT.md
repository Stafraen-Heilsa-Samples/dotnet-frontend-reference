# CI/CD and Deployment

This document explains the GitHub Actions workflows, Docker image creation, and ArgoCD deployment process for the Authorization UI Web application.

## Overview

The application uses a GitOps deployment model with the following components:

- **GitHub Actions**: Builds, tests, and packages the application
- **GitHub Container Registry (GHCR)**: Stores Docker images
- **ArgoCD**: Deploys to Kubernetes clusters
- **Kubernetes**: Runs the application in production

## GitHub Actions Workflows

The workflows are located in `.github/workflows/` and follow a numbered naming convention indicating their execution order.

### 01-pr-submitted.yml

This workflow runs when a pull request is opened, synchronized, or reopened.

**Trigger**:
```yaml
on:
  pull_request:
    types: [opened, synchronize, reopened]
```

**Jobs**:

1. **Verify Job**: Validates the PR name and extracts version information
   - Extracts version prefix (release, qa, test)
   - Extracts PR ID for tracking
   - Validates naming conventions

2. **Build & Test Job**: Builds and tests the application
   - Sets up .NET 10.0 SDK
   - Restores NuGet packages
   - Builds the solution in Release mode
   - Runs unit tests
   - Publishes the web application

3. **Upload Artifacts**: Stores build outputs
   - `.publishservice__` - Published application files
   - `.kubefiles__` - Kubernetes manifests
   - `.githubfiles__` - GitHub-related files

4. **Auto-Approve PR**: Conditionally approves PRs for test/qa branches

### 02-pr-approved.yml

This workflow runs when a PR is approved and the branch prefix is release, qa, or test.

**Trigger**:
```yaml
on:
  pull_request_review:
    types: [submitted]
```

**Conditions**:
- Review state is "approved"
- Branch prefix is one of: release, qa, test

**Jobs**:

1. **Tag Branch**: Creates a git tag for versioning
   - Tag format: `{version}-{runid}`

2. **Docker Build**: Builds and pushes the Docker image
   - Builds from Dockerfile
   - Pushes to GitHub Container Registry
   - Tags based on branch prefix:
     - `release/*` → `latest`
     - `qa/*` → `latest-qa`
     - Other → `latest-dev`

3. **Update ArgoCD**: Updates Kubernetes manifests
   - Clones the `<env>-argo-infra-repo` repository
   - Updates the container tag in deployment manifests
   - Commits and pushes changes
   - ArgoCD detects changes and deploys

4. **Auto-Close**: Closes empty PRs if applicable

### main-merged-run-qualitygates.yml

This workflow runs when changes are merged to the main branch.

**Trigger**:
```yaml
on:
  push:
    branches: [main]
```

**Jobs**:

1. **Quality Gates**: Runs code quality checks
   - SonarCloud analysis (if enabled)
   - Additional quality metrics

### maintenance-clean-packages.yml

This workflow performs periodic cleanup of old package versions.

**Trigger**: Scheduled or manual

**Jobs**:

1. **Clean Packages**: Removes old versions from GitHub Packages

## Docker Build

### Dockerfile

The Dockerfile builds a production-ready container image:

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Clients/AuthorizationWebClient/AuthorizationWebClient.csproj" \
    -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Directorate.Health.AuthorizationUI.Clients.AuthorizationWebClient.dll"]
```

### Image Tags

Docker images are tagged based on the source branch:

| Branch Pattern | Image Tag |
|----------------|-----------|
| `release/*` | `latest` |
| `qa/*` | `latest-qa` |
| `test/*` | `latest-dev` |

### Registry

Images are stored in GitHub Container Registry:
```
ghcr.io/<org>/authorization-ui-web:{tag}
```

## Kubernetes Deployment

### Manifest Location

Kubernetes manifests are stored in `.kube/deployments/authorization-ui-web/`.

### Deployment Configuration

The deployment uses Helm-style templating:

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: authorization-ui-web
spec:
  replicas: {{ .Values.REPLICAS }}
  selector:
    matchLabels:
      app: authorization-ui-web
  template:
    metadata:
      labels:
        app: authorization-ui-web
      annotations:
        vault.hashicorp.com/agent-inject: "true"
        vault.hashicorp.com/agent-init-first: "true"
        vault.hashicorp.com/role: "<vault-role>"
        vault.hashicorp.com/agent-inject-secret-appsettings.json: "<vault-secret-path>"
    spec:
      serviceAccountName: "<service-account>"
      containers:
      - name: authorization-ui-web
        image: ghcr.io/<org>/authorization-ui-web:{{ .Values.CONTAINER_TAG }}
        command: ["/bin/bash", "-c"]
        args:
        - |
          cp /vault/secret/appsettings.json appsettings.override.json
          dotnet Directorate.Health.AuthorizationUI.Clients.AuthorizationWebClient.dll
        ports:
        - containerPort: 8080
        env:
        - name: ASPNETCORE_ENVIRONMENT
          value: "{{ .Values.ASPNETCORE_ENVIRONMENT }}"
        livenessProbe:
          httpGet:
            path: /system/alive
            port: 8080
          initialDelaySeconds: 60
          periodSeconds: 120
        readinessProbe:
          httpGet:
            path: /system/ready
            port: 8080
          initialDelaySeconds: 60
          periodSeconds: 300
        resources:
          requests:
            memory: "256Mi"
            cpu: "100m"
          limits:
            memory: "512Mi"
            cpu: "500m"
```

### Key Features

**Vault Integration**: Secrets are injected via HashiCorp Vault sidecar:
- The Vault agent runs as an init container
- Secrets are written to `/vault/secret/`
- The application copies secrets to `appsettings.override.json`

**Health Probes**:
- Liveness probe: `/system/alive` every 120 seconds
- Readiness probe: `/system/ready` every 300 seconds
- Initial delay: 60 seconds for application startup

**Resource Limits**:
- Memory: 256Mi request, 512Mi limit
- CPU: 100m request, 500m limit

### Service Configuration

```yaml
apiVersion: v1
kind: Service
metadata:
  name: authorization-ui-web
spec:
  type: LoadBalancer
  ports:
  - port: 80
    targetPort: 8080
  selector:
    app: authorization-ui-web
```

## ArgoCD Integration

### GitOps Workflow

1. CI workflow updates the `<env>-argo-infra-repo` repository
2. ArgoCD watches the repository for changes
3. When changes are detected, ArgoCD syncs the cluster state
4. The new container image is deployed

### Environment Mapping

| Branch | ArgoCD Environment | Image Tag |
|--------|-------------------|-----------|
| `release/*` | Production | `latest` |
| `qa/*` | QA/Staging | `latest-qa` |
| `test/*` | Development | `latest-dev` |

### Sync Policy

ArgoCD is configured with:
- Automatic sync on repository changes
- Self-healing to revert manual changes
- Pruning of removed resources

## Deployment Process

### Standard Deployment Flow

1. Developer creates a feature branch
2. Developer opens a PR against `main`
3. CI runs build and tests (01-pr-submitted.yml)
4. Reviewer approves the PR
5. CI builds Docker image and updates ArgoCD (02-pr-approved.yml)
6. ArgoCD deploys to the appropriate environment
7. PR is merged to `main`
8. Quality gates run on main branch

### Hotfix Deployment

For urgent fixes:
1. Create a `release/*` branch from `main`
2. Apply the fix
3. Open and approve PR
4. CI deploys directly to production

### Rollback

To rollback a deployment:
1. Identify the previous working image tag
2. Update the ArgoCD manifest with the previous tag
3. ArgoCD syncs and deploys the previous version

Alternatively, use ArgoCD's built-in rollback feature.

## Monitoring Deployments

### GitHub Actions

Monitor workflow runs at:
```
https://github.com/Stafraen-Heilsa/<your-repo>/actions
```

### ArgoCD Dashboard

Monitor deployments in the ArgoCD web UI:
- Application health status
- Sync status
- Resource tree
- Deployment history

### Application Health

After deployment, verify:
1. Liveness probe passes (`/system/alive`)
2. Readiness probe passes (`/system/ready`)
3. Metrics are being collected (`/system/metrics`)
4. Logs show successful startup

## Troubleshooting

### Build Failures

1. Check the GitHub Actions log for error details
2. Verify NuGet package restore succeeded
3. Check for compilation errors
4. Verify tests pass locally

### Deployment Failures

1. Check ArgoCD sync status
2. Review Kubernetes events: `kubectl describe pod <pod-name>`
3. Check container logs: `kubectl logs <pod-name>`
4. Verify Vault secrets are injected correctly

### Health Check Failures

1. Check application logs for startup errors
2. Verify configuration is correct
3. Check backend API connectivity
4. Review resource limits (OOM kills)

## Branch Naming Conventions

Branches follow the naming rules in Handbók um afhendingu hugbúnaðar (delivery handbook), chapter 6.3. Names are lowercase and the PR title equals the branch name.

| Pattern | Purpose | Deployment Target |
|---------|---------|-------------------|
| `release/YYYY.MM.DD` or `release/YYYY.MM.DD-hotfixN` | Production releases (empty PR) | Pre-Production, Production |
| `qa/YYYY.MM.DD-rcNN` | Test releases (empty PR) | Pre-Production |
| `test/YYYY.MM.DD` | Development releases (empty PR) | Development |
| `feature/<description>` | New functionality or a change | None (PR only, AI review) |
| `bug/<description>` | Bug fixes | None (PR only, AI review) |
| `hotfix/YYYY.MM.DD-<description>` | Emergency fix, created by the buyer's technical lead only | Via `release/YYYY.MM.DD-hotfixN` |

## Security Considerations

### Secrets Management

- Secrets are stored in HashiCorp Vault
- Secrets are never committed to source control
- Vault agent injects secrets at runtime

### Image Security

- Images are scanned for vulnerabilities
- Base images are from official Microsoft sources
- Images are signed and verified

### Access Control

- GitHub Actions uses OIDC for authentication
- ArgoCD uses RBAC for access control
- Kubernetes uses service accounts with minimal permissions
