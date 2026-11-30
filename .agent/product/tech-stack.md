# Tech Stack

## Runtime
- .NET 10.0, C# with nullable reference types, target `net10.0`

## UI Framework
- ASP.NET Core Razor Pages with server-side rendering
- Razor Class Libraries (RCLs) per functional area
- HTMX 2.0 for dynamic content updates
- Htmx.TagHelpers for server-side integration
- Toastify.js for notifications, Font Awesome 6.7 for icons

## Authentication
- Island.is OpenID Connect (national identity provider)
- SAGA token authentication (system-to-system)
- Cookie-based session authentication
- Multi-auth via `Directorate.Health.Library.CoreAuthentication`
- Token exchange with EL authorization service

## Validation
- FluentValidation with HTMX-aware auto-validation

## Observability
- Serilog with ECS format, Coralogix aggregation
- Prometheus metrics at `/system/metrics`
- Health checks at `/system/alive` and `/system/ready`
- Tracing with correlation-id, session-id, action-id headers

## Localization
- Icelandic (is) primary, English (en) secondary
- .resx resource files with suffix naming convention

## Code Quality
- StyleCop.Analyzers, SonarAnalyzer.CSharp, Microsoft.CodeAnalysis.NetAnalyzers
- TreatWarningsAsErrors in Debug and Release
- EmitCompilerGeneratedFiles for source generators

## Deployment
- Docker on Kubernetes, ArgoCD GitOps
- HashiCorp Vault for secrets, GitHub Actions CI/CD

## Directorate NuGet Packages
Source: https://nuget.pkg.github.com/Stafraen-Heilsa/index.json

| Package | Purpose |
|---------|---------|
| Directorate.Health.Library.IslandIsAuthentication | Island.is OpenID Connect with token exchange |
| Directorate.Health.Library.CoreAuthentication | AddMultiAuthentication policy selector (cookie/apikey/saga/OIDC) |
| Directorate.Health.Library.SagaAuthentication | SAGA token authentication |
| Directorate.Health.Library.AspMiddleware | AddTracingMiddleware, UseTracingMiddleware, header propagation |
| Directorate.Health.Library.AspRclExtensions | HTMX helpers, partial view extensions |
| Directorate.Health.Library.AspRclLocalization | Localization for Razor Class Libraries |
| directorate.health.library.asprclsourcegenerators | HxTargets, PartialViewNames source generators |
| Directorate.Health.Library.LandlaeknirUi | UI component library, tag helpers, layouts |
| Directorate.Health.Library.Serilog | AddLoggingConfiguration, UseLogging, ECS format |
| Directorate.Health.Library.Prometheus | AddPrometheusMetrics, UsePrometheusMetrics |
| Directorate.Health.Library.HealthChecks | AddHealthMonitoring, UseHealthMonitoring |
| Directorate.Health.Library.AspRcl.VersionEndpoint | /version endpoint for Razor projects |
| Directorate.Health.Library.AuthorizationServiceSDK | Auth service API client |
| Digital.Health.Library.DependencyInjection | AddServiceRegistries assembly scanning |
| Digital.Health.Library.DependencyInjection.Abstractions | IServiceRegistry interface |
