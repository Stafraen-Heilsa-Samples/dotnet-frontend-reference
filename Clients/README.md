# Clients - Application Entry Point

This folder contains the executable web application that serves as the entry point for the frontend. In the Onion Architecture, the Clients layer is the outermost layer that composes all other layers together and configures the application's middleware pipeline, dependency injection, and startup behavior.

## Place in Onion Architecture

The Clients layer sits at the outermost ring of the Onion Architecture. It is the composition root where all dependencies are wired together and the application is configured. This layer has knowledge of all inner layers and is responsible for:

- Bootstrapping the application
- Configuring the middleware pipeline
- Registering all services in the dependency injection container
- Loading configuration from various sources
- Setting up authentication and authorization
- Configuring logging and monitoring

## Relationship to Other Layers

The Clients layer depends on all other layers in the application:

- **Core** - Uses configuration models and providers
- **DependencyInjection** - Calls the central service registration
- **Pages** - References Razor Class Libraries for UI components
- **Managers** - Indirectly through DI registration
- **Repositories** - Indirectly through DI registration
- **Services** - Indirectly through DI registration

No other layer should have a direct dependency on the Clients layer. The Clients layer is the only layer that should reference the executable project types (Web SDK).

## Internal Libraries Used in This Layer

| Package | Description |
|---------|-------------|
| Directorate.Health.Library.AspMiddleware | Standard ASP.NET middleware implementations including tracing, logging, and exception handling middleware for web applications |
| Directorate.Health.Library.AspRlc.VersionEndpoint | Standardized version endpoint for ASP.NET Razor web projects that exposes build and version information |
| Directorate.Health.Library.CoreAuthentication | Standard implementation of core authentication functionality including multi-policy authentication and default cookie authentication |
| Directorate.Health.Library.HealthChecks | Utility methods to standardize the way ASP.NET health checks are implemented, providing `/system/alive` and `/system/ready` endpoints |
| Directorate.Health.Library.IslandIsAuthentication | Extension methods that register the Island.is OpenID Connect authentication flow for .NET Razor or MVC projects |
| Directorate.Health.Library.Prometheus | Utility methods to standardize Prometheus metrics collection and exposure via `/system/metrics` endpoint |
| Directorate.Health.Library.Serilog | Utility methods to standardize Serilog logging configuration with ECS format for Coralogix integration |

## Structure

The Clients folder typically contains a single web client project with the following structure:

```
Clients/
└── YourWebClient/
    ├── YourWebClient.csproj    # Web SDK project file
    ├── Program.cs              # Application entry point and configuration
    ├── appsettings.json        # Base configuration
    ├── appsettings.*.json      # Environment-specific configuration
    ├── Pages/                  # Root-level Razor pages (Index, Error, etc.)
    │   ├── Index.cshtml
    │   ├── Error.cshtml
    │   └── Shared/             # Shared layouts and partials
    ├── wwwroot/                # Static assets (CSS, JS, images)
    ├── ExceptionHandlers/      # Custom exception handling middleware
    └── Resources/              # Localization resources
```

### Program.cs

The `Program.cs` file is the main entry point and should follow this general structure:

1. **Bootstrap Logger** - Configure Serilog for startup logging
2. **Configuration Loading** - Load from appsettings.json, environment variables, and Vault-injected overrides
3. **Service Registration** - Call `AddServiceRegistries()` to register all services
4. **Authentication Setup** - Configure Island.is authentication with token exchange
5. **Middleware Pipeline** - Configure the request processing pipeline in the correct order
6. **System Endpoints** - Map health check and metrics endpoints

### Middleware Pipeline Order

The middleware pipeline should be configured in this order:

1. `UseRouting()` - Enable endpoint routing
2. `UseSession()` - Session state management
3. `UseLogging()` - Request/response logging
4. `UseTracingMiddleware()` - Distributed tracing
5. `HtmxAuthenticationMiddleware` - Handle HTMX authentication redirects
6. `UseOutputCache()` - Response caching
7. `UseAuthentication()` - Cookie and OIDC authentication
8. `UseAuthorization()` - Enforce authorization policies

## Do's and Don'ts

### Do's

- Keep Program.cs focused on configuration and composition
- Use the ServiceRegistry pattern for modular DI registration
- Configure authentication with fallback authorization policy requiring specific claims
- Load configuration from multiple sources with proper override order
- Configure health checks for Kubernetes liveness and readiness probes
- Set up structured logging with correlation IDs for distributed tracing
- Use HTMX authentication middleware to handle authentication redirects in partial requests

### Don'ts

- Don't put business logic in the Clients layer
- Don't reference domain-specific types directly; use interfaces from inner layers
- Don't hardcode configuration values; use the Options pattern
- Don't skip the authorization fallback policy; all endpoints should require authentication by default
- Don't forget to configure the Vault-injected appsettings.override.json for production secrets
- Don't add custom middleware without considering its position in the pipeline
