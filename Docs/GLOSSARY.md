# Glossary

This glossary provides definitions of codebase-specific terms, component names, and technical concepts used throughout the Authorization UI Web application.

## Application Components

### AuthorizationWebClient

The main ASP.NET Core 10.0 web application host. Entry point at `Clients/AuthorizationWebClient/Program.cs`. Composes all UI modules, managers, and infrastructure. This is the only runnable project in the solution.

### AuthorizationPages

Razor Class Library providing UI for managing Users, Roles, Applications, and Institutions. Located at `Pages/AuthorizationPages/`. Uses HTMX for dynamic updates without full page reloads.

### ApikeysPages

Razor Class Library for API key management (creation, scoping, configuration). Located at `Pages/ApikeysPages/`. Handles Authority/Environment/SystemName key generation.

### PagesShared

Shared Razor Class Library containing common layouts, partials, and UI components used by both AuthorizationPages and ApikeysPages. Located at `Pages/PagesShared/`.

## Business Logic Layer

### AuthManager

Business logic manager for the authorization domain (Users, Roles, Applications, Institutions). Provides interfaces: `IUserManager`, `IRoleManager`, `IApplicationManager`, `IInstitutionManager`. Located at `Managers/AuthManager/`.

### ApikeyManager

Business logic manager for the API key domain. Separates reads (`IApikeySearchManager`) from writes (`IApikeyEditorManager`) using a CQRS-inspired pattern. Located at `Managers/ApikeyManager/`.

### CQRS-Inspired Pattern

Command Query Responsibility Segregation pattern where read operations (queries) are separated from write operations (commands). In this application, `IApikeySearchManager` handles reads while `IApikeyEditorManager` handles writes. This is a deviation from standard .NET patterns where a single manager would handle both.

## Data Access Layer

### AuthorizationServiceApiAccess

HTTP client layer for communicating with the external Authorization Service API (`auth-service`). Contains 7 API access interfaces. Located at `Repositories/AuthorizationServiceApiAccess/`. Uses `Authorization.Service.Contracts` NuGet package for DTOs.

### IUserApiAccess

Interface for user-related API operations (`GetUsersAsync`, `SearchUsersAsync`, `CreateUserAsync`, `UpdateUserAsync`). Implementation: `Auth/UserApiAccess.cs`. Endpoint: `/api/authorizations/users`.

### IApikeyApiAccess

Interface for API key operations (`GetApikeysAsync`, `CreateApikeyAsync`, `UpdateApiKeyAsync`). Implementation: `Apikeys/ApikeyApiAccess.cs`. Endpoint: `/api/apikeys/`.

### ServiceRegistry

Class implementing `IServiceRegistry` for registering services in the DI container. Each layer project has one. Configures HttpClient instances with retry handling, header propagation, and authentication headers.

### EnsureSuccessAsync

Extension method from `Directorate.Health.Library.HttpExtensions` that validates HTTP responses and parses RFC 7807 ProblemDetails on errors. Provides better error messages than the standard `EnsureSuccessStatusCode()`.

## View Models and Entities

### SelectedUserModel

View model for user management pages. Contains `User`, `ModelAction`, and `SelectList` fields for AllRoles, AllApplications, AllInstitutions. Located at `Pages/AuthorizationPages/Areas/Authorization/PageModels/Users/`.

### ViewApikeyModel

View model for API key management. Contains `Apikey`, `NewApikeyValues`, `ModelAction`, and SelectLists for AllScopes, AllSettings. Located at `Pages/ApikeysPages/Areas/Apikeys/PageModels/ViewApikey/`.

### ModelAction

Enum indicating current UI operation: `View` (read-only), `Create` (new entity), `Edit` (modify existing). Drives conditional logic in page handlers and view rendering.

### UserRole

Junction entity linking Users to Roles. Contains `UserId`, `RoleId`, `ApplicationId`, `InstitutionId`, `Enabled`. Represents a user's role assignment in a specific context.

### ScopeType

Entity representing an API key scope (permission). Defines what operations an API key can perform. Managed via `IApikeyScopeApiAccess`.

### SettingType / SettingInfo

Configuration key-value pairs associated with API keys. `SettingType` defines available settings; `SettingInfo` contains specific values for an API key instance.

## Authentication and Authorization

### Island.is Authentication

Iceland's national identity provider integration using OpenID Connect. Configured via `AddIslandIsAuthenticationWithTokenExchange()` in `Program.cs`. Uses `Directorate.Health.Library.IslandIsAuthentication` package.

### Token Exchange

The process of exchanging an Island.is token for a long-lived JWT from `auth-service` that contains application-specific roles. This is a deviation from standard OpenID Connect where the identity provider's token would be used directly.

### Fallback Authorization Policy

Default authorization policy requiring authenticated user + `Authorized.AuthorizationWebUI` claim. Applied to all pages unless marked `[AllowAnonymous]`. Configured in `Program.cs`.

### NationalId (Kennitala)

Icelandic national identification number. Format: 10-character string. Primary user identifier in the system.

## HTMX Integration

### HTMX

JavaScript library for AJAX, WebSockets, and Server Sent Events via HTML attributes. Version 1.9.0. Used throughout UI for dynamic updates without full page reloads. See [HTMX Documentation](https://htmx.org/docs/).

### HX-Request Header

HTTP header sent by HTMX on all requests. Value: `true`. Used by server-side code to detect HTMX requests and return partial views instead of full pages.

### HX-Redirect Header

HTTP header returned by the server to trigger a full page navigation in HTMX. Used by `HtmxAuthenticationMiddleware` to handle authentication redirects properly.

### HtmxAuthenticationMiddleware

Custom middleware from `Directorate.Health.Library.AspRclExtensions` that intercepts 302 redirects during HTMX requests and converts them to 204 responses with `HX-Redirect` headers. Prevents the login page from being rendered inside a partial element.

### HtmxCompatibleExceptionHandler

Exception handler from `Directorate.Health.Library.AspRclExtensions` that returns JSON error responses for HTMX requests instead of full error pages.

### MapHtmxAntiforgeryScript

Endpoint serving JavaScript to automatically include antiforgery tokens in HTMX POST/PATCH/DELETE requests. Prevents CSRF attacks.

## Internal Libraries (Directorate.Health.Library.*)

### Library.IslandIsAuthentication

Internal NuGet package providing Island.is OpenID Connect integration with token exchange. Configures authentication schemes, cookie handling, and token exchange with `auth-service`.

### Library.AspRclExtensions

Internal NuGet package providing HTMX middleware and helpers. Includes `HtmxAuthenticationMiddleware` and `HtmxCompatibleExceptionHandler`.

### Library.HttpExtensions

Internal NuGet package providing HTTP client extensions. Includes `EnsureSuccessAsync()` for enhanced error handling and `AddRetryHandling()` for Polly-based retry with jittered backoff.

### Library.AspMiddleware

Internal NuGet package providing ASP.NET middleware helpers. Includes `AddHttpClientWithPropagation()` for HTTP client configuration with header propagation and DNS caching.

### Library.HealthChecks

Internal NuGet package providing health check standardization. Exposes `/system/alive` (liveness) and `/system/ready` (readiness) endpoints for Kubernetes probes.

### Library.Prometheus

Internal NuGet package providing Prometheus metrics integration. Exposes `/system/metrics` endpoint for Prometheus scraping.

### Library.Serilog

Internal NuGet package providing Serilog configuration with Elastic Common Schema (ECS) formatting for structured logging.

## Infrastructure and Configuration

### Options Pattern

Standard .NET pattern for strongly-typed configuration access. Configuration classes are bound to `appsettings.json` sections and injected via `IOptions<T>`. See [Official Docs](https://learn.microsoft.com/aspnet/core/fundamentals/configuration/options).

### IHttpClientFactory

Standard .NET pattern for efficient HTTP client management. Handles DNS changes, connection pooling, and handler lifecycle. See [Official Docs](https://learn.microsoft.com/aspnet/core/fundamentals/http-requests).

### Polly

.NET resilience library used for retry handling. Configured via `AddRetryHandling()` with jittered exponential backoff to prevent thundering herd problems. See [Polly Documentation](https://www.pollydocs.org).

### RFC 7807 ProblemDetails

Standard format for HTTP API error responses. Used by `auth-service` for validation errors. Parsed by `EnsureSuccessAsync()` to provide detailed error messages.

## Build and Deployment

### Directory.Build.props

MSBuild file defining solution-wide properties: target framework (net10.0), code analyzers (StyleCop, SonarAnalyzer), versioning, and warning treatment. Applies to all projects.

### ArgoCD

GitOps continuous delivery tool for Kubernetes deployments. CI workflow updates Kubernetes manifests in a separate repository, and ArgoCD syncs changes to the cluster.

### GitHub Container Registry (GHCR)

Docker image registry storing `authorization-ui-web` images. Tags: `latest` (release branches), `latest-qa` (qa branches), `latest-dev` (other branches).

## Validation

### FluentValidation

Validation library used via `FluentValidation.AspNetCore`. Auto-validation enabled with `AddFluentValidationAutoValidation()`. Rules defined in `Services/Validators/`.

### ResourceNotFoundException

Custom exception thrown when API returns success but empty/null entity array. Indicates API contract violation vs. legitimate not-found scenario.

## Localization

### IViewLocalizer

ASP.NET Core service for view-level localization. Injected into Razor pages. Retrieves translations from `.resx` files based on current culture.

### CookieRequestCultureProvider

Provider storing user's language selection in a cookie (`.AspNetCore.Culture`). Persists across sessions. Supports Icelandic (`is`) and English (`en`).

## External Services

### auth-service

The backend Authorization Service API that this UI communicates with. Provides JWT token management, API key administration, and user authorization data. The backend repository is internal to Stafræn Heilsa.

### Authorization.Service.Contracts

NuGet package containing DTOs (Data Transfer Objects) shared between this UI and `auth-service`. Ensures type-safe communication between the frontend and backend.
