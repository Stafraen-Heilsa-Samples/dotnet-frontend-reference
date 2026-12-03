# Architecture

This document describes the high-level architecture of the Authorization UI Web application, explaining the layered design, how components interact with each other, and where the solution uses standard .NET patterns versus custom implementations.

## Architectural Overview

The application follows a layered modular architecture with clear separation of concerns. Each layer has a specific responsibility and communicates only with adjacent layers, promoting maintainability and testability.

![Architecture Layers](img/architecture-layers.png)

This architecture follows the standard ASP.NET Core layered application pattern ([Official Docs](https://learn.microsoft.com/aspnet/core/fundamentals/)), but with some organization-specific customizations that are important to understand.

## Layer Descriptions

### Presentation Layer (Clients/AuthorizationWebClient)

The presentation layer is the entry point and web host for the entire application. It uses the standard ASP.NET Core hosting model ([Official Docs](https://learn.microsoft.com/aspnet/core/fundamentals/host/generic-host)) with some organization-specific customizations.

Key responsibilities include application startup and configuration, middleware pipeline orchestration, authentication and authorization setup, static asset serving, and exception handling.

The main entry point is `Program.cs`, which configures the application builder, registers all services, and sets up the middleware pipeline in the correct order.

**Standard .NET Pattern**: The application uses the minimal hosting model introduced in .NET 6, where `Program.cs` contains both service registration and middleware configuration without a separate `Startup.cs` class.

### UI Layer (Pages/)

The UI layer consists of three Razor Class Libraries (RCLs) that provide the user interface. This is a standard ASP.NET Core pattern ([Official Docs](https://learn.microsoft.com/aspnet/core/razor-pages/ui-class)), but this application uses it more aggressively than typical projects to enforce modularity.

**AuthorizationPages** handles the management of Users, Roles, Applications, and Institutions. It provides listing pages, detail views, and edit forms for each entity type.

**ApikeysPages** manages API Keys, Scopes, and Settings. It allows administrators to create, view, and modify API keys along with their associated permissions and configuration.

**PagesShared** contains common layouts, UI components, and shared Razor partials used by both AuthorizationPages and ApikeysPages.

**Why RCLs?** Instead of having all pages in the main web project, splitting UI into separate RCLs:
- Enforces domain boundaries (Authorization vs API Keys)
- Allows independent compilation and testing
- Enables potential reuse across different host applications
- Keeps the main web project focused on hosting concerns

Each UI project follows a consistent pattern where entities have display and edit mode partials (e.g., `_DisplayUser.cshtml` and `_EditUser.cshtml`), enabling seamless HTMX-powered transitions between viewing and editing data.

### Business Logic Layer (Managers/)

The Managers layer encapsulates business rules and orchestrates data access operations. It acts as an intermediary between the UI layer and the data access layer.

**AuthManager** provides interfaces for user management (`IUserManager`), role management (`IRoleManager`), application management (`IApplicationManager`), and institution management (`IInstitutionManager`).

**ApikeyManager** separates read operations from write operations using a CQRS-inspired pattern. It provides `IApikeySearchManager` for querying API keys and `IApikeyEditorManager` for creating and modifying them, along with `IApikeyScopeManager` and `IApikeySettingManager` for managing related entities.

**Deviation from Standard**: The CQRS-inspired separation in ApikeyManager is not a standard .NET pattern. Most applications would have a single `IApikeyManager` interface. This separation:
- Makes intent clearer (reading vs modifying)
- Allows different authorization rules for reads vs writes
- Enables different optimization strategies (e.g., caching for reads)

### Data Access Layer (Repositories/AuthorizationServiceApiAccess)

The data access layer contains HTTP client implementations for communicating with the external Authorization Service API. It uses the standard `IHttpClientFactory` pattern ([Official Docs](https://learn.microsoft.com/aspnet/core/fundamentals/http-requests)) with organization-specific extensions.

The layer provides seven API access interfaces organized into two domains:

For the Auth domain: `IUserApiAccess`, `IRoleApiAccess`, `IApplicationApiAccess`, `IInstitutionApiAccess`, and `ITokenExchangeApiAccess`.

For the Apikeys domain: `IApikeyApiAccess`, `IApikeyScopeApiAccess`, and `IApikeySettingsApiAccess`.

**Internal Library Usage**: Instead of using the standard `services.AddHttpClient()`, this layer uses `AddHttpClientWithPropagation()` from `Directorate.Health.Library.AspMiddleware`. This extension:
- Configures header propagation for distributed tracing
- Sets `SocketsHttpHandler` with a 5-minute DNS cache lifetime to avoid stale DNS entries
- Uses `SetHandlerLifetime(Timeout.InfiniteTimeSpan)` to prevent handler recycling

All implementations also use `AddRetryHandling()` from `Directorate.Health.Library.HttpExtensions`, which adds Polly-based jittered exponential backoff for transient failures.

### Core Infrastructure (Core/)

The Core layer provides foundational components consumed across all other layers:

**Configuration** contains configuration classes that bind to `appsettings.json` sections using the standard .NET Options pattern ([Official Docs](https://learn.microsoft.com/aspnet/core/fundamentals/configuration/options)).

**Providers** offers common service providers and utilities, depending on `Directorate.Health.Library.StandardProviders`.

**DependencyInjection** contains `ServiceRegistry` implementations that configure services for the dependency injection container. This is a **deviation from standard** - see the "Service Registration Pattern" section below.

## Service Registration Pattern (Deviation from Standard)

Instead of the common pattern of writing extension methods like `services.AddMyFeature()` per assembly, this application uses a custom `IServiceRegistry` interface:

```csharp
public interface IServiceRegistry
{
    void Register(IServiceCollection services, IConfiguration configuration);
}
```

Each module implements this interface, and the central `AddServiceRegistries()` extension gathers and runs them all:

```csharp
// In Program.cs
builder.Services.AddServiceRegistries(builder.Configuration);

// This discovers and invokes all IServiceRegistry implementations:
// - AuthorizationServiceApiAccess.ServiceRegistry
// - AuthManager.ServiceRegistry
// - ApikeyManager.ServiceRegistry
// - etc.
```

**Why this deviation?** This pattern provides centralized discovery of module registrations, making it easier to reason about what's registered without hunting through multiple extension methods. When adding new modules, you simply implement `IServiceRegistry` in your project.

**Standard .NET approach** would be to create extension methods like `services.AddAuthManager()` for each module ([Official Docs](https://learn.microsoft.com/aspnet/core/fundamentals/dependency-injection)).

## Middleware Pipeline

The ASP.NET Core middleware pipeline ([Official Docs](https://learn.microsoft.com/aspnet/core/fundamentals/middleware)) is configured in a specific order to ensure proper request handling. The order matters because each middleware can short-circuit the pipeline or modify the request/response.

1. **UseRouting** - Enables endpoint routing
2. **UseSession** - Enables session state for cookie-based authentication
3. **UseLogging** - Adds request/response logging via Serilog
4. **UseTracingMiddleware** - Adds trace identifiers for distributed tracing
5. **HtmxAuthenticationMiddleware** - Handles HTMX-specific authentication concerns (see below)
6. **UseOutputCache** - Enables response caching ([Official Docs](https://learn.microsoft.com/aspnet/core/performance/caching/output))
7. **UseHealthMonitoring** - Exposes health check endpoints at `/system/alive` and `/system/ready`
8. **UsePrometheusMetrics** - Exposes metrics endpoint at `/system/metrics`
9. **UseAuthentication** - Authenticates requests using configured schemes
10. **UseAuthorization** - Authorizes requests against policies
11. **MapHtmxAntiforgeryScript** - Provides antiforgery tokens for HTMX requests
12. **UseLocalization** - Enables multi-language support (Icelandic and English)
13. **MapRazorPages** - Maps Razor Page endpoints

### HtmxAuthenticationMiddleware (Internal Library)

This middleware from `Directorate.Health.Library.AspRclExtensions` is critical for HTMX integration. It intercepts 302 redirects during HTMX requests and converts them to 204 responses with `HX-Redirect` headers:

![HTMX Auth Redirect Flow](img/htmx-auth-redirect-flow.png)

Without this middleware, when a user's session expires during an HTMX partial request, the 302 redirect to Island.is would render the login page inside the partial element, breaking the UI. The middleware ensures HTMX triggers a full page navigation instead.

## Authentication Flow

The application uses Island.is for authentication via OpenID Connect ([Official Docs](https://learn.microsoft.com/aspnet/core/security/authentication/openid-connect)), but with a critical addition: **token exchange**.

![Authentication Flow](img/authentication-flow.png)

### Standard OpenID Connect vs. This Application

In a standard OpenID Connect flow, the application would use the Island.is token directly. This application instead exchanges the Island.is token for a long-lived JWT from `auth-service` that contains application-specific roles.

The authentication is configured using `Directorate.Health.Library.IslandIsAuthentication`:

```csharp
// In Program.cs
builder.Services
    .AddIslandIsAuthenticationWithTokenExchange(builder.Configuration, ApplicationName)
    .AddCookieAuthentication(builder.Configuration);
```

This single call configures:
- OpenID Connect with Island.is as the identity provider
- Session-based cookie authentication for Razor Pages
- Token exchange with `auth-service` to obtain a JWT with application-specific roles
- Strongly opinionated defaults for `OpenIdConnectOptions` (issuer validation, scopes, PKCE)

### Fallback Authorization Policy (Deviation from Standard)

The application configures a fallback authorization policy that requires a custom claim:

```csharp
builder.Services
    .AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .RequireClaim($"Authorized.{ApplicationName}")
        .Build());
```

This is a **deviation from standard** - most applications just require `RequireAuthenticatedUser()`. This application requires the `Authorized.AuthorizationWebUI` claim, which is issued by `auth-service` after token exchange. This ensures that only users explicitly authorized for this application can access it, even if they have valid Island.is credentials.

**Standard .NET approach** would be to use role-based or policy-based authorization ([Official Docs](https://learn.microsoft.com/aspnet/core/security/authorization/policies)).

## Data Flow

Understanding how data flows through the layers is essential for debugging and extending the application.

![Request Flow](img/request-flow-user-edit.png)

### View Flow (Reading Data)

When a user navigates to the Users page:

1. **Razor Page Handler** (`Users.cshtml.cs`) receives the GET request
2. **Handler calls Manager** - `IUserManager.GetUsersAsync()`
3. **Manager calls Data Access** - `IUserApiAccess.GetUsersAsync()`
4. **Data Access makes HTTP request** - `GET /api/authorizations/users`
5. **Response handling** - `EnsureSuccessAsync()` validates the response, then deserializes JSON
6. **Data flows back up** - Each layer returns the data to its caller
7. **Razor Page renders** - The page model populates and the view renders

### Edit Flow (HTMX Partial Updates)

When a user clicks Edit on a user row:

1. **HTMX sends request** - `hx-get="/Authorization/ViewUser?handler=EditPartial&id=123"`
2. **Handler loads data** - Calls `IUserManager.GetUserAsync(id)` plus dropdown data
3. **Handler returns partial** - `return Partial("_EditUser", model)`
4. **HTMX swaps content** - The edit form replaces the display view

When the user saves:

1. **HTMX sends POST** - `hx-post="/Authorization/ViewUser?handler=Save"`
2. **FluentValidation validates** - Input is validated before processing
3. **Handler calls Manager** - `IUserManager.UpdateUserAsync(user)`
4. **Manager calls Data Access** - `IUserApiAccess.UpdateUserAsync(user)`
5. **Data Access makes HTTP request** - `PUT /api/authorizations/users/{id}`
6. **Handler returns partial** - `return Partial("_DisplayUser", model)` on success
7. **HTMX swaps content** - The display view replaces the edit form

### HTTP Client Flow

All HTTP requests to `auth-service` go through a configured pipeline:

![HTTP Client Flow](img/http-client-flow.png)

The key components are:
- **AddHttpClientWithPropagation** - Configures header propagation and DNS caching
- **AddRetryHandling** - Adds Polly-based retry with jittered backoff
- **EnsureSuccessAsync** - Validates response and parses RFC 7807 ProblemDetails on errors

## Cross-Cutting Concerns

### Logging

The application uses Serilog for structured logging with Elastic Common Schema formatting. Logs include trace identifiers for correlation across distributed systems.

### Metrics

Prometheus metrics are collected and exposed via the `/system/metrics` endpoint. This includes HTTP request metrics, cache hit/miss ratios, and custom application metrics.

### Health Checks

Health check endpoints are exposed at `/system/alive` for liveness and `/system/ready` for readiness. The readiness check includes verification of the Authorization Service API availability.

### Exception Handling

The application uses a custom `HtmxCompatibleExceptionHandler` that returns appropriate responses for both full page requests and HTMX partial requests. Exceptions are logged with full context for debugging.
