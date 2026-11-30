# Configuration and Infrastructure

This document covers application configuration, dependency injection setup, and infrastructure components like health checks and metrics.

## Configuration Overview

The application uses the standard .NET configuration system ([Official Docs](https://learn.microsoft.com/aspnet/core/fundamentals/configuration)) with multiple configuration sources layered in order of precedence:

1. **appsettings.json** - Default configuration values
2. **appsettings.override.json** - Environment-specific overrides (from deployment)
3. **Environment variables** - Runtime configuration (used in Kubernetes)
4. **User secrets** - Local development secrets ([Official Docs](https://learn.microsoft.com/aspnet/core/security/app-secrets))

This is the standard ASP.NET Core configuration precedence. In Kubernetes deployments, environment variables are typically injected from ConfigMaps and Secrets.

## Configuration Files

### appsettings.json

The main configuration file contains default values for all settings:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "System.Net.Http.HttpClient": "Warning",
      "System.Net.Http": "Warning"
    }
  },
  "Serilog": {
    "Using": ["Serilog.Sinks.Console"],
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft.AspNetCore": "Warning",
        "System.Net.Http": "Warning"
      }
    },
    "WriteTo": [
      {
        "Name": "Console",
        "Args": {
          "formatter": "Elastic.CommonSchema.Serilog.EcsTextFormatter, Elastic.CommonSchema.Serilog"
        }
      }
    ],
    "Enrich": ["FromLogContext", "WithMachineName", "WithThreadId"],
    "Properties": {
      "Application": "AuthorizationUIWeb"
    }
  },
  "AllowedHosts": "*",
  "Island": {
    "Domain": "https://<identity-provider-authority>",
    "ClientId": "<client-id>",
    "ClientSecret": "",
    "RedirectUri": "https://localhost:7069/callback",
    "CallbackPath": "/callback",
    "SignedOutRedirectUri": "https://localhost:7069/signedout",
    "AccessDeniedPath": "/accessdenied",
    "Scope": "<scope>",
    "AuthorizationEndpoint": "https://<identity-provider-authority>/connect/authorize",
    "TokenEndpoint": "https://<identity-provider-authority>/connect/token",
    "WellKnownUrl": "https://<identity-provider-authority>/.well-known/openid-configuration/jwks",
    "EndSessionEndpoint": "https://<identity-provider-authority>/connect/endsession"
  },
  "Session": {
    "Cookie.ExpireTimeSpanMin": 5,
    "Cookie.HttpOnly": true,
    "Cookie.SameSite": "None",
    "Cookie.SecurePolicy": "Always"
  },
  "AuthorizationService": {
    "BaseAddress": "https://localhost:60995/",
    "TimeoutSec": 300,
    "Authorization": ""
  }
}
```

### appsettings.override.json

This file is not committed to source control and contains environment-specific values. In production, it is injected by the deployment system (Vault/Kubernetes).

### User Secrets

For local development, sensitive values like `ClientSecret` can be stored in user secrets:

```bash
dotnet user-secrets set "Island:ClientSecret" "your-secret-value"
```

The User Secrets ID is `Directorate.Health.AuthorizationWebUI`.

## Configuration Sections

### Island.is Authentication

The `Island` section configures OpenID Connect authentication with Island.is:

| Setting | Description |
|---------|-------------|
| Domain | Island.is identity server base URL |
| ClientId | Application client ID registered with Island.is |
| ClientSecret | Client secret for authentication (stored in secrets) |
| RedirectUri | URL to redirect after successful authentication |
| CallbackPath | Path for the authentication callback |
| SignedOutRedirectUri | URL to redirect after logout |
| AccessDeniedPath | Path for access denied page |
| Scope | OAuth scope for the application |
| AuthorizationEndpoint | Island.is authorization endpoint |
| TokenEndpoint | Island.is token endpoint |
| WellKnownUrl | JWKS endpoint for token validation |
| EndSessionEndpoint | Island.is logout endpoint |

### Authorization Service

The `AuthorizationService` section configures the backend API connection:

| Setting | Description |
|---------|-------------|
| BaseAddress | Base URL of the Authorization Service API |
| TimeoutSec | HTTP request timeout in seconds |
| Authorization | Optional authorization header value |

### Session

The `Session` section configures session cookie behavior:

| Setting | Description |
|---------|-------------|
| Cookie.ExpireTimeSpanMin | Session cookie expiration in minutes |
| Cookie.HttpOnly | Whether the cookie is HTTP-only |
| Cookie.SameSite | SameSite cookie policy |
| Cookie.SecurePolicy | Cookie security policy |

### Serilog

The `Serilog` section configures structured logging:

| Setting | Description |
|---------|-------------|
| Using | Serilog sink assemblies to load |
| MinimumLevel | Default and per-namespace log levels |
| WriteTo | Log output destinations and formatters |
| Enrich | Log enrichers to add context |
| Properties | Static properties added to all logs |

## Configuration Classes

### BaseHttpApiConfiguration

Base class for HTTP API configuration:

```csharp
public class BaseHttpApiConfiguration
{
    public string BaseAddress { get; set; } = string.Empty;
    public int TimeoutSec { get; set; } = 15;
    public string? Authorization { get; set; }
}
```

### AuthorizationServiceConfiguration

Configuration for the Authorization Service API:

```csharp
public class AuthorizationServiceConfiguration : BaseHttpApiConfiguration
{
    public const string SectionName = "AuthorizationService";
}
```

Usage with the Options pattern:

```csharp
services.Configure<AuthorizationServiceConfiguration>(
    configuration.GetSection(AuthorizationServiceConfiguration.SectionName));
```

## Dependency Injection

The application uses ASP.NET Core's built-in dependency injection container ([Official Docs](https://learn.microsoft.com/aspnet/core/fundamentals/dependency-injection)).

### Service Registration Pattern (Deviation from Standard)

Instead of the common pattern of writing extension methods like `services.AddMyFeature()` per assembly, this application uses a custom `IServiceRegistry` interface:

```csharp
public interface IServiceRegistry
{
    void Register(IServiceCollection services, IConfiguration configuration);
}
```

Each layer implements this interface to register its services:

```csharp
public class ServiceRegistry : IServiceRegistry
{
    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddTransient<IUserManager, UserManager>();
        // ... other registrations
    }
}
```

**Why this deviation?** This pattern provides centralized discovery of module registrations, making it easier to reason about what's registered without hunting through multiple extension methods. When adding new modules, you simply implement `IServiceRegistry` in your project.

**Standard .NET approach** would be to create extension methods like `services.AddAuthManager()` for each module.

### Composition Root

The `ServiceRegistryExtensions` class in the DependencyInjection project discovers and invokes all registries:

```csharp
public static class ServiceRegistryExtensions
{
    public static IServiceCollection AddServiceRegistries(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Discover and invoke all IServiceRegistry implementations
        var registries = new IServiceRegistry[]
        {
            new AuthorizationServiceApiAccess.ServiceRegistry(),
            new AuthManager.ServiceRegistry(),
            new ApikeyManager.ServiceRegistry(),
            // ... other registries
        };

        foreach (var registry in registries)
        {
            registry.Register(services, configuration);
        }

        return services;
    }
}
```

### Service Lifetimes

The application uses appropriate service lifetimes:

- **Singleton**: Configuration options, caches
- **Scoped**: Per-request services (not commonly used)
- **Transient**: Managers, API access implementations

## Health Checks

The application exposes health check endpoints for Kubernetes probes.

### Endpoints

- `/system/alive` - Liveness probe (is the application running?)
- `/system/ready` - Readiness probe (is the application ready to serve traffic?)

### Configuration

Health checks are configured in `Program.cs`:

```csharp
builder.Services
    .AddPrometheusMetrics()
    .AddHealthMonitoring();

// In the middleware pipeline
app.UseHealthMonitoring();
```

### Custom Health Checks

The `AuthorizationApiHealthCheck` verifies the backend API is available:

```csharp
services.AddHealthChecks()
    .AddCheck<AuthorizationApiHealthCheck>(
        nameof(AuthorizationApiHealthCheck),
        tags: [Library.HealthChecks.Constants.ReadyTag]);
```

The `ReadyTag` ensures this check is only included in the readiness probe, not the liveness probe.

## Metrics

The application exposes Prometheus metrics for monitoring.

### Endpoint

Metrics are exposed at `/system/metrics` in Prometheus text format.

### Configuration

```csharp
builder.Services.AddPrometheusMetrics();

// In the middleware pipeline
app.UsePrometheusMetrics();
```

### Available Metrics

The application exposes standard ASP.NET Core metrics plus custom metrics:

- HTTP request duration and count
- Memory and CPU usage
- Cache hit/miss ratios
- Custom application metrics

## Logging

The application uses Serilog for structured logging with Elastic Common Schema formatting.

### Configuration

Logging is configured in `Program.cs`:

```csharp
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .Enrich.WithProperty("Application", ApplicationName)
    .Enrich.WithSpanTimingMilliseconds()
    .CreateBootstrapLogger();

builder.AddLoggingConfiguration();
```

### Log Levels

Log levels are configured per namespace to reduce noise:

- `Default`: Information
- `Microsoft.AspNetCore`: Warning
- `System.Net.Http`: Warning

### Structured Logging

Use structured logging with named parameters:

```csharp
_logger.LogInformation("Creating user with email {Email}", user.Email);
```

### Request Logging

The `ExceptionLoggingMiddleware` logs HTTP request/response details for non-success responses.

## Caching

### Output Caching

The application uses ASP.NET Core output caching for response caching:

```csharp
builder.Services.AddOutputCache();

// In the middleware pipeline
app.UseOutputCache();
```

### Memory Caching

In-memory caching is available for application data:

```csharp
builder.Services.AddMemoryCache();
```

## Antiforgery

Antiforgery protection is configured for HTMX requests:

```csharp
builder.Services.AddAntiforgery();

// In the middleware pipeline
app.MapHtmxAntiforgeryScript();
```

The `MapHtmxAntiforgeryScript()` endpoint serves JavaScript that automatically includes antiforgery tokens in HTMX POST/PATCH requests.

## Cookie Policy

Cookies are configured with secure defaults:

```csharp
builder.Services.Configure<CookiePolicyOptions>(options =>
{
    options.Secure = CookieSecurePolicy.Always;
});

// In the middleware pipeline
app.UseCookiePolicy();
```

## Directory.Build.props

Solution-wide MSBuild properties are defined in `Directory.Build.props`:

```xml
<Project>
    <PropertyGroup>
        <TargetFramework>net10.0</TargetFramework>
        <Nullable>enable</Nullable>
        <ImplicitUsings>enable</ImplicitUsings>
        <GenerateDocumentationFile>true</GenerateDocumentationFile>
    </PropertyGroup>

    <!-- Code analyzers -->
    <PropertyGroup>
        <CodeAnalysisRuleSet>$(SolutionDir)global.ruleset</CodeAnalysisRuleSet>
    </PropertyGroup>

    <ItemGroup>
        <PackageReference Include="Microsoft.CodeAnalysis.NetAnalyzers" Version="10.0.100" />
        <PackageReference Include="SonarAnalyzer.CSharp" Version="10.15.0.120848" />
        <PackageReference Include="StyleCop.Analyzers" Version="1.2.0-beta.556" />
    </ItemGroup>

    <!-- Warning treatment -->
    <PropertyGroup Condition=" '$(Configuration)' == 'Debug' ">
        <TreatWarningsAsErrors>false</TreatWarningsAsErrors>
    </PropertyGroup>
    <PropertyGroup Condition=" '$(Configuration)' == 'Release' ">
        <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
    </PropertyGroup>
</Project>
```

### Key Settings

- **TargetFramework**: net10.0
- **Nullable**: Enabled for null safety
- **ImplicitUsings**: Enabled for cleaner code
- **GenerateDocumentationFile**: Required for XML documentation
- **TreatWarningsAsErrors**: False in Debug, True in Release

### Code Analyzers

The solution uses multiple code analyzers:

- **Microsoft.CodeAnalysis.NetAnalyzers**: .NET code quality rules
- **SonarAnalyzer.CSharp**: SonarQube/SonarCloud rules
- **StyleCop.Analyzers**: Code style rules

## Versioning

Version information is embedded in assemblies via `Directory.Build.props`:

```xml
<Version>0.0.1</Version>
<FileVersion>0.0.1</FileVersion>
<InformationalVersion>{"version": "2025.09.27", "runid":"304328", "commitsha":"..."}</InformationalVersion>
```

The `InformationalVersion` contains JSON with CI build metadata, updated automatically during CI builds.
