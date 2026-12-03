# Project Structure

This document provides a detailed breakdown of the directory structure, explaining the purpose of each folder and key files within the solution.

## Root Directory

```
authorization-ui-web/
├── .github/                    # GitHub Actions workflows and configuration
├── .kube/                      # Kubernetes deployment manifests
├── Clients/                    # Main web application host
├── Core/                       # Infrastructure and configuration
├── DependencyInjection/        # Service registration and composition
├── Docs/                       # Developer documentation
├── Managers/                   # Business logic layer
├── Pages/                      # UI Razor Class Libraries
├── Repositories/               # HTTP client layer for external APIs
├── Services/                   # Cross-cutting services (validators)
├── Tests/                      # Unit test projects
├── AuthorizationWebUI.sln      # Visual Studio solution file
├── Directory.Build.props       # Solution-wide MSBuild properties
├── Dockerfile                  # Container build instructions
├── global.ruleset              # Code analysis rules
├── stylecop.json               # StyleCop configuration
└── SonarLint.xml               # SonarLint configuration
```

## Clients Directory

The Clients directory contains the main web application host.

```
Clients/
└── AuthorizationWebClient/
    ├── ExceptionHandlers/
    │   ├── ExceptionLoggingMiddleware.cs    # Logs HTTP request/response details
    │   ├── HtmxCompatibleExceptionHandler.cs # Returns HTMX-compatible error responses
    │   └── ProblemDetailsExtensions.cs       # RFC 7807 problem details helpers
    ├── Pages/
    │   ├── Index.cshtml                      # Landing page
    │   ├── Index.cshtml.cs                   # Landing page code-behind
    │   ├── Open.cshtml                       # Public pages
    │   └── Shared/                           # Shared layouts and partials
    ├── wwwroot/
    │   ├── css/
    │   │   └── view-transitions.css          # CSS view transitions
    │   └── js/                               # Client-side JavaScript
    ├── Program.cs                            # Application entry point
    ├── appsettings.json                      # Default configuration
    └── AuthorizationWebClient.csproj         # Project file
```

**Program.cs** is the main entry point that configures the ASP.NET Core application, registers all services, and sets up the middleware pipeline. It handles authentication setup with Island.is, configures HTMX support, and registers health checks and metrics.

**appsettings.json** contains the default configuration including Island.is authentication settings, Authorization Service connection details, session configuration, and Serilog logging settings.

## Pages Directory

The Pages directory contains three Razor Class Libraries that provide the user interface.

```
Pages/
├── AuthorizationPages/
│   ├── Areas/Authorization/Pages/
│   │   ├── Index.cshtml                     # Authorization area landing
│   │   ├── Users.cshtml                     # User listing page
│   │   ├── ViewUser.cshtml                  # User detail/edit page
│   │   ├── Roles.cshtml                     # Role listing page
│   │   ├── Applications.cshtml              # Application listing page
│   │   ├── Institutions.cshtml              # Institution listing page
│   │   └── Shared/                          # Partials for display/edit modes
│   │       ├── _DisplayUser.cshtml          # User display partial
│   │       ├── _EditUser.cshtml             # User edit partial
│   │       └── ...
│   ├── PageModels/
│   │   └── Users/
│   │       └── SelectedUserModel.cs         # View model for user management
│   ├── Resources/                           # Localization resource files
│   │   ├── Pages.Users.is.resx              # Icelandic translations
│   │   └── Pages.Users.en.resx              # English translations
│   └── wwwroot/                             # Static assets
│
├── ApikeysPages/
│   ├── Areas/Apikeys/Pages/
│   │   ├── Index.cshtml                     # API keys area landing
│   │   ├── ViewApikey.cshtml                # API key detail/edit page
│   │   └── Shared/                          # Partials for display/edit modes
│   ├── PageModels/
│   │   └── ViewApikey/
│   │       ├── ViewApikeyModel.cs           # View model for API key management
│   │       └── NewApikeyModel.cs            # Model for creating new API keys
│   └── Resources/                           # Localization resource files
│
├── PagesShared/
│   ├── Areas/Shared/Pages/
│   │   └── Shared/                          # Common layouts and components
│   │       ├── _Layout.cshtml               # Main layout template
│   │       └── _Navigation.cshtml           # Navigation component
│   └── wwwroot/                             # Shared static assets
│
└── TokenExchangePages/
    └── Areas/TokenExchange/Pages/           # Token exchange UI pages
```

Each page follows a consistent pattern with a `.cshtml` file for the Razor markup and a `.cshtml.cs` file for the page model containing handler methods.

## Managers Directory

The Managers directory contains the business logic layer.

```
Managers/
├── AuthManager/
│   ├── Interfaces/
│   │   ├── IUserManager.cs                  # User management interface
│   │   ├── IRoleManager.cs                  # Role management interface
│   │   ├── IApplicationManager.cs           # Application management interface
│   │   ├── IInstitutionManager.cs           # Institution management interface
│   │   └── ITokenExchangeManager.cs         # Token exchange interface
│   ├── UserManager.cs                       # User management implementation
│   ├── RoleManager.cs                       # Role management implementation
│   ├── ApplicationManager.cs                # Application management implementation
│   ├── InstitutionManager.cs                # Institution management implementation
│   ├── TokenExchangeManager.cs              # Token exchange implementation
│   ├── ServiceRegistry.cs                   # DI registration for this layer
│   └── AuthManager.csproj                   # Project file
│
└── ApikeyManager/
    ├── Interfaces/
    │   ├── IApikeySearchManager.cs          # API key query interface
    │   ├── IApikeyEditorManager.cs          # API key modification interface
    │   ├── IApikeyScopeManager.cs           # Scope management interface
    │   └── IApikeySettingManager.cs         # Setting management interface
    ├── ApikeySearchManager.cs               # API key query implementation
    ├── ApikeyEditorManager.cs               # API key modification implementation
    ├── ApikeyScopeManager.cs                # Scope management implementation
    ├── ApikeySettingManager.cs              # Setting management implementation
    ├── ServiceRegistry.cs                   # DI registration for this layer
    └── ApikeyManager.csproj                 # Project file
```

The ApikeyManager uses a CQRS-inspired pattern, separating read operations (Search) from write operations (Editor).

## Repositories Directory

The Repositories directory contains HTTP client implementations for the external Authorization Service API.

```
Repositories/
└── AuthorizationServiceApiAccess/
    ├── Auth/
    │   ├── Interfaces/
    │   │   ├── IUserApiAccess.cs            # User API interface
    │   │   ├── IRoleApiAccess.cs            # Role API interface
    │   │   ├── IApplicationApiAccess.cs     # Application API interface
    │   │   ├── IInstitutionApiAccess.cs     # Institution API interface
    │   │   └── ITokenExchangeApiAccess.cs   # Token exchange API interface
    │   ├── UserApiAccess.cs                 # User API implementation
    │   ├── RoleApiAccess.cs                 # Role API implementation
    │   ├── ApplicationApiAccess.cs          # Application API implementation
    │   ├── InstitutionApiAccess.cs          # Institution API implementation
    │   └── TokenExchangeApiAccess.cs        # Token exchange API implementation
    │
    ├── Apikeys/
    │   ├── Interfaces/
    │   │   ├── IApikeyApiAccess.cs          # API key API interface
    │   │   ├── IApikeyScopeApiAccess.cs     # Scope API interface
    │   │   └── IApikeySettingsApiAccess.cs  # Settings API interface
    │   ├── ApikeyApiAccess.cs               # API key API implementation
    │   ├── ApikeyScopeApiAccess.cs          # Scope API implementation
    │   └── ApikeySettingsApiAccess.cs       # Settings API implementation
    │
    ├── HealthChecks/
    │   └── AuthorizationApiHealthCheck.cs   # Health check for API availability
    │
    ├── Constants.cs                         # HTTP client name constant
    ├── ServiceRegistry.cs                   # DI registration and HttpClient setup
    └── AuthorizationServiceApiAccess.csproj # Project file
```

## Core Directory

The Core directory contains infrastructure and configuration components.

```
Core/
├── Configuration/
│   ├── Exceptions/
│   │   └── ResourceNotFoundException.cs     # Custom exception for missing resources
│   ├── Interfaces/
│   │   └── DependencyInjection/
│   │       └── IServiceRegistry.cs          # Service registration interface
│   ├── BaseHttpApiConfiguration.cs          # Base class for HTTP API settings
│   ├── AuthorizationServiceConfiguration.cs # Authorization Service settings
│   └── Configuration.csproj                 # Project file
│
└── Providers/
    ├── Interfaces/                          # Provider interfaces
    ├── Providers.csproj                     # Project file
    └── ...                                  # Provider implementations
```

## DependencyInjection Directory

The DependencyInjection directory contains the composition root for service registration.

```
DependencyInjection/
└── DependencyInjection/
    ├── ServiceRegistryExtensions.cs         # Extension methods for IServiceCollection
    └── DependencyInjection.csproj           # Project file
```

The `ServiceRegistryExtensions` class provides the `AddServiceRegistries` method that discovers and invokes all `IServiceRegistry` implementations across the solution.

## Services Directory

The Services directory contains cross-cutting services.

```
Services/
└── Validators/
    ├── Interfaces/                          # Validator interfaces
    ├── Validators.csproj                    # Project file
    └── ...                                  # FluentValidation rule implementations
```

## Tests Directory

The Tests directory contains the unit test suite.

```
Tests/
└── UnitTests/
    ├── Providers/                           # Tests for provider classes
    ├── Managers/                            # Tests for manager classes
    ├── Validators/                          # Tests for validators
    ├── UnitTests.csproj                     # Test project file
    └── ...                                  # Test fixtures and helpers
```

The test project uses xUnit as the test framework, Moq for mocking, and FluentAssertions for assertions.

## GitHub Workflows Directory

The `.github/workflows` directory contains CI/CD pipeline definitions.

```
.github/
└── workflows/
    ├── 01-pr-submitted.yml                  # Build and test on PR
    ├── 02-pr-approved.yml                   # Docker build and deploy on approval
    ├── main-merged-run-qualitygates.yml     # Quality gates on main branch
    └── maintenance-clean-packages.yml       # Package cleanup maintenance
```

## Kubernetes Directory

The `.kube` directory contains Kubernetes deployment manifests.

```
.kube/
└── deployments/
    └── authorization-ui-web/
        ├── templates/
        │   └── deployment.yaml              # Kubernetes Deployment manifest
        └── values.yaml                      # Helm values
```

## Key Configuration Files

**Directory.Build.props** defines solution-wide MSBuild properties including the target framework (net10.0), code analyzers (StyleCop, SonarAnalyzer), versioning, and warning treatment. It applies to all projects in the solution.

**global.ruleset** contains code analysis rules that apply to all projects, defining which warnings should be treated as errors.

**stylecop.json** configures StyleCop code style rules, including naming conventions and documentation requirements.

**SonarLint.xml** configures SonarLint rules for additional code quality checks.

**Dockerfile** defines the container build process for deployment to Kubernetes.
