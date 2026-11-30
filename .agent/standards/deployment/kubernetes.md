# Kubernetes Deployment

ArgoCD GitOps with Helm charts in `.kube/`.

## Flow
GitHub Actions builds image -> pushes to GitHub Container Registry -> updates tag in ArgoCD infra repo -> ArgoCD syncs.

## Image Tags
- `release/*` -> `latest`
- `qa/*` -> `latest-qa`
- `test/*` -> `latest-dev`

## Health Probes
- Liveness: `/system/alive` (port 8080)
- Readiness: `/system/ready` (port 8080)

## Vault Integration
Secrets injected via Vault Agent init container. Startup copies output to `appsettings.override.json`.

Each service runs under its own ServiceAccount (`templates/serviceaccount.yaml`) and the `<vault-role>`
Vault role. The ServiceAccount name must equal the secret path segment `<vault-secret-path>`.
Never use a shared `<service-account>` or a broad, unscoped Vault role.

## Prometheus
```yaml
prometheus.io/scrape: "true"
prometheus.io/path: "/system/metrics"
```

## Rules
- Never hardcode secrets; use Vault
- Always configure liveness and readiness probes (readiness `periodSeconds` <= 30, liveness <= 60)
- Use `imagePullPolicy: Always` with static tags
