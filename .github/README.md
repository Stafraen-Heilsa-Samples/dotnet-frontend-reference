# .github - CI/CD Workflows

This folder contains GitHub Actions workflow definitions that automate the build, test, and deployment pipeline for the application. These workflows are triggered by pull request events and implement a multi-stage deployment process that integrates with ArgoCD for Kubernetes deployments.

## Relationship to Other Layers

The CI/CD workflows operate at the infrastructure level, outside the Onion Architecture layers. They orchestrate the build and deployment of all application layers by compiling the solution, running tests, building Docker images, and updating Kubernetes manifests. The workflows interact with external systems including GitHub Container Registry (GHCR), SonarCloud for code quality analysis, and the ArgoCD GitOps repositories for deployment.

## Workflow Files

### 01-pr-submitted.yml

This workflow is triggered when a pull request is opened, synchronized, reopened, or edited. It performs the following steps:

1. **Verify PR Name** - Extracts version and prefix (release/qa/test) from the PR branch name using the `Stafraen-Heilsa/github-actions/general/verify-pr-name` action
2. **Build and Test** - Builds the .NET solution and runs unit tests using the `Stafraen-Heilsa/github-actions/.NET/actions/build-and-test` action
3. **SonarCloud Analysis** - Performs static code analysis (can be disabled for test branches)
4. **Publish Service** - Publishes the main web client project using the `Stafraen-Heilsa/github-actions/.NET/actions/publish-project` action
5. **Upload Artifacts** - Uploads the published service, Kubernetes files, and GitHub workflow files as artifacts for use in subsequent workflows
6. **Auto-Approve PR** - Automatically approves the PR if conditions are met using the `Stafraen-Heilsa/github-actions/general/auto-approve-pr` action

### 02-pr-approved.yml

This workflow is triggered when a pull request review is submitted with approval. It performs the following steps:

1. **Verify PR Name** - Re-validates the PR name to extract version and prefix
2. **Tag Branch** - Creates a Git tag in the format `{prefix}-{version}` (e.g., `release-1.2.3`, `qa-1.2.3`, `test-1.2.3`)
3. **Build Docker Image** - Downloads the published service artifact and builds a Docker image using the `Stafraen-Heilsa/github-actions/docker/container-repo` action
4. **Push to GHCR** - Pushes the Docker image to GitHub Container Registry with appropriate tags:
   - `release/` branches get the `latest` tag
   - `qa/` branches get the `latest-qa` tag
   - `test/` branches get the `latest-dev` tag
5. **Update ArgoCD Files** - Updates the Kubernetes manifests in the ArgoCD repository using the `Stafraen-Heilsa/github-actions/kube/deploy-argocd-files` action
6. **Auto-Close PR** - Automatically closes the PR after successful deployment

### main-merged-run-qualitygates.yml

This workflow is triggered when code is pushed to the `main` branch or `feature/*` branches. It performs quality checks including:

1. **Build Solution** - Builds the entire solution to verify compilation
2. **Run Tests** - Executes unit tests
3. **SonarCloud Analysis** - Updates the SonarCloud quality gate status for the main branch

### maintenance-clean-packages.yml

This workflow performs housekeeping on Docker images in the GitHub Container Registry:

1. **Delete Untagged Versions** - Removes untagged Docker images, keeping the latest 3 versions
2. Triggered on deployment events or manually via workflow dispatch

## Branch Naming Convention

The workflows rely on a specific branch naming convention to determine the deployment environment:

| Branch Prefix | Environment | Docker Tag | Git Tag Format |
|---------------|-------------|------------|----------------|
| `release/X.Y.Z` | Production | `latest` | `release-X.Y.Z` |
| `qa/X.Y.Z` | QA/Staging | `latest-qa` | `qa-X.Y.Z` |
| `test/X.Y.Z` | Development | `latest-dev` | `test-X.Y.Z` |

## Required Secrets

The workflows require the following GitHub secrets to be configured:

| Secret | Purpose |
|--------|---------|
| `REPOSITORY_TOKEN` | Token for accessing private NuGet packages |
| `REPOSITORY_USER` | Username for NuGet package authentication |
| `SONAR_TOKEN` | SonarCloud authentication token |
| `PERSONAL_TOKEN_PR_AUTOAPPROVE` | Personal access token for auto-approving PRs |
| `PERSONAL_TOKEN_K8_ARGOS_PPT_PROJECT` | Token for updating ArgoCD repository |

## Customization

When using this template for a new project, update the following values in the workflow files:

1. **Workflow names** - Update the `name` field to match your service name
2. **IMAGE_NAME** - Update the `env.IMAGE_NAME` variable to your service name
3. **project-path** - Update the path to your main web client project in the publish step
4. **service-name** - Update the service name in the Docker and ArgoCD steps
5. **sonar-project-key** - Update to your SonarCloud project key
6. **sonar-exclusions** - Adjust the exclusion patterns as needed for your project structure
