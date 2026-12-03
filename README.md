# ASP.NET Front-end architecture

This project is a technical reference architecture implementation for ASP.NET Razor based website solutions using HTMX.

This project implements all aspects of the Directorate development guide.

This project is based on the real world application used for authorizations within the Directorate, AuthorizationsUIWeb project.

## About this reference

This repository is a reference implementation of [`Stafraen-Heilsa/template-repo-dotnet-frontend`](https://github.com/Stafraen-Heilsa/template-repo-dotnet-frontend) ("Leið A"): it shows what the template looks like once a real application has been built on it.

- It is **illustrative**. Do not copy code from it into a delivery without review.
- Start new projects from the template, not from this repository.
- All secrets, hostnames, identity-provider settings, Vault names and infrastructure repository names are placeholders (`<client-id>`, `<vault-role>`, `https://your-service.example.is`, ...).
- National IDs in tests are the official Þjóðskrá test persons, not real people.
- Package versions in this repository are indicative. They show which packages are used, not which versions to pin. Projects delivered to Stafræn Heilsa must use versions that include the latest security patches and must keep them current, as described in the development handbook (Þróunarhandbók) and technology policy (Tæknistefna).

## Architecture Overview

The solution follows the Onion Architecture pattern: dependencies point inward, and inner layers know nothing about outer layers.

1. **Core** - configuration models, providers and exceptions with no external dependencies
2. **Managers** - business logic and orchestration between the UI and data access
3. **Repositories** - HTTP clients for the backend Authorization Service API
4. **Services** - cross-cutting services such as validators
5. **Pages** - Razor Class Libraries (RCLs), one per functional area
6. **Clients** - the executable web application that composes all layers

## Folder Structure

```
dotnet-frontend-reference/
├── .agent/                     # Standards and product context for AI coding agents
├── .github/                    # CI/CD workflow definitions
│   └── workflows/              # GitHub Actions workflow files
├── .kube/                      # Kubernetes deployment manifests
│   └── deployments/            # Helm chart templates for ArgoCD
├── Clients/                    # Executable web application
│   └── AuthorizationWebClient/ # Main ASP.NET Core Razor application
├── Core/                       # Shared infrastructure and configuration
│   ├── Configuration/          # Configuration models and options
│   └── Providers/              # Session and authentication providers
├── DependencyInjection/        # Central DI registration
├── Docs/                       # Developer documentation (start at Docs/INDEX.md)
├── Infrastructure/             # Layer guidance only; shared libraries come from NuGet
├── Managers/                   # Business logic layer
│   ├── ApikeyManager/
│   └── AuthManager/
├── Pages/                      # UI layer (Razor Class Libraries)
│   ├── PagesShared/            # Shared constants, models and partials
│   ├── ApikeysPages/
│   ├── AuthorizationPages/
│   ├── CrossDomainPages/
│   └── TokenExchangePages/
├── Repositories/               # API access layer
│   └── AuthorizationServiceApiAccess/  # HTTP client implementations
├── Services/                   # Cross-cutting services
│   └── Validators/             # FluentValidation validators
└── Tests/
    └── UnitTests/              # Unit, architecture and code-quality tests
```

## Root-Level Files

| File | Purpose |
|------|---------|
| `AuthorizationWebUI.sln` | Solution file that organizes all projects. |
| `Directory.Build.props` | MSBuild properties for all projects: target framework (net10.0), nullable reference types, analyzers, versioning. |
| `global.ruleset` | Analyzer rule configuration shared by all projects. |
| `stylecop.json` | StyleCop code-style configuration. |
| `SonarLint.xml` | SonarLint static-analysis settings. |
| `Dockerfile` / `.dockerignore` | Production container image build. |

## Getting Started

1. Install the .NET 10 SDK.
2. Configure access to the Stafraen-Heilsa NuGet feed (`https://nuget.pkg.github.com/Stafraen-Heilsa/index.json`); the `Directorate.Health.Library.*` packages are restored from it.
3. Replace the placeholders in `Clients/AuthorizationWebClient/appsettings.json` and store the client secret with `dotnet user-secrets`.
4. Run `dotnet build AuthorizationWebUI.sln`, then `dotnet test`.

The application needs a running backend Authorization Service and an OpenID Connect identity provider to do anything useful; without them it only serves as code to read.

## Key Technologies

- **.NET 10.0** and **ASP.NET Core Razor Pages**
- **Razor Class Libraries (RCL)** - modular UI by functional area
- **HTMX** - dynamic updates without a client-side framework
- **FluentValidation** - declarative validation of request models
- **Island.is authentication** - OpenID Connect with token exchange
- **Serilog** - structured logging in ECS format
- **Prometheus** - metrics

## Development Guidelines

- Keep the Onion Architecture layer separation.
- Use dependency injection and the ServiceRegistry pattern for modular registration.
- Use HTMX for dynamic UI updates instead of client-side JavaScript frameworks.
- Follow the naming conventions and analyzer rules; warnings are errors.
- Write unit tests for business logic in the Managers layer.

## Related Documentation

- [`Docs/INDEX.md`](Docs/INDEX.md) - developer documentation for this application
- [`.github/README.md`](.github/README.md) - CI/CD workflows
- [`.kube/README.md`](.kube/README.md) - Kubernetes deployment
- `README.md` in each layer folder - layer-specific guidance
- [`.agent/README.md`](.agent/README.md) - standards for AI coding agents
