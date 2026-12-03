# Repositories - API Access Layer

This folder contains the data access layer for the frontend application, which is responsible for communicating with backend APIs via HTTP. In a frontend application following the Onion Architecture, this layer abstracts the HTTP communication details and provides a clean interface for the Managers layer to interact with external services.

## Place in Onion Architecture

The Repositories layer sits between the Core layer and the Managers layer in the Onion Architecture. It is an infrastructure concern that implements the data access abstractions. In a frontend application, the repositories are HTTP client implementations that communicate with backend APIs.

Following the development handbook (Þróunarhandbók, appendix on solution layering and folder structure), projects under `Repositories/` are named by data source: `…ApiAccess` for external APIs (as here), `…DataAccess` for databases, `…StreamAccess` / `…QueueAccess` for queues and `…FileAccess` for files. A Razor frontend normally only needs `…ApiAccess` projects.

This layer is responsible for:

- HTTP client configuration and lifecycle management
- Request serialization and response deserialization
- Error handling and retry logic for transient failures
- Header propagation for distributed tracing
- Health checks for backend API connectivity

## Relationship to Other Layers

The Repositories layer has the following relationships:

- **Core** - Uses configuration models (BaseHttpApiConfiguration) for API client settings
- **Managers** - Provides interfaces that Managers use to access backend data
- **Clients** - Registered in the DI container by the Clients layer
- **DependencyInjection** - Contains ServiceRegistry for registering API access services

The Repositories layer should not depend on Pages, Services, or Managers layers. It provides interfaces that are consumed by the Managers layer.

## Internal Libraries Used in This Layer

| Package                                      | Description                                                                                                                        |
|----------------------------------------------|------------------------------------------------------------------------------------------------------------------------------------|
| Directorate.Health.Library.HttpExtensions    | Standard ASP.NET HTTP extension logic including retry policies with jittered exponential backoff for transient fault handling      |
| Directorate.Health.Library.AspMiddleware     | Standard ASP.NET middleware implementations including header propagation for X-Correlation-Id                                      |
| Directorate.Health.Library.HealthChecks      | Utility methods for implementing health checks that verify backend API connectivity                                                |
| Directorate.Health.Library.StandardProviders | Standard providers for DateTime, Guid, etc. that can be injected for testability                                                   |
| *.Contracts                                  | Public API contracts (DTOs) for the backend service (published Contract assembly), providing type-safe request and response models |

## Structure

The Repositories folder is typically organized by the backend service being accessed:

```
Repositories/
└── AuthorizationServiceApiAccess/
    ├── AuthorizationServiceApiAccess.csproj  # Project file
    ├── ServiceRegistry.cs                     # DI registration
    ├── Constants.cs                           # HTTP client names and constants
    ├── HealthChecks/
    │   └── AuthorizationApiHealthCheck.cs    # Backend connectivity health check
    ├── Auth/
    │   ├── Interfaces/
    │   │   ├── IUserApiAccess.cs             # User operations interface
    │   │   ├── IRoleApiAccess.cs             # Role operations interface
    │   │   ├── IApplicationApiAccess.cs      # Application operations interface
    │   │   └── IInstitutionApiAccess.cs      # Institution operations interface
    │   ├── UserApiAccess.cs                  # User HTTP client implementation
    │   ├── RoleApiAccess.cs                  # Role HTTP client implementation
    │   ├── ApplicationApiAccess.cs           # Application HTTP client implementation
    │   └── InstitutionApiAccess.cs           # Institution HTTP client implementation
    └── Apikeys/
        ├── Interfaces/
        │   ├── IApikeyApiAccess.cs           # API key operations interface
        │   ├── IApikeyScopeApiAccess.cs      # Scope operations interface
        │   └── IApikeySettingsApiAccess.cs   # Settings operations interface
        ├── ApikeyApiAccess.cs                # API key HTTP client implementation
        ├── ApikeyScopeApiAccess.cs           # Scope HTTP client implementation
        └── ApikeySettingsApiAccess.cs        # Settings HTTP client implementation
```

### HTTP Client Configuration

HTTP clients are configured using `IHttpClientFactory` with named clients:

```csharp
services.AddHttpClient(Constants.AuthorizationServiceClientName, (sp, client) =>
{
    var config = sp.GetRequiredService<IOptions<AuthorizationServiceConfiguration>>().Value;
    client.BaseAddress = new Uri(config.BaseAddress);
    client.Timeout = TimeSpan.FromSeconds(config.TimeoutSec);
    client.DefaultRequestHeaders.Add("Authorization", config.Authorization);
});
```

### Retry Policy

HTTP clients should be configured with Polly retry policies for transient fault handling:

- Retry on HTTP 503 (Service Unavailable)
- Retry on network timeouts
- Use jittered exponential backoff to prevent thundering herd

### Error Handling

Backend APIs return RFC 7807 Problem Details on errors. The Repositories layer should parse these responses and throw appropriate exceptions:

- `ValidationException` for 400 Bad Request with validation errors
- `ResourceNotFoundException` for 404 Not Found
- `AuthenticationException` for 401 Unauthorized
- `AuthorizationException` for 403 Forbidden

## Do's and Don'ts

### Do's

- Use `IHttpClientFactory` for HTTP client lifecycle management
- Configure retry policies for transient fault handling
- Propagate correlation IDs via X-Correlation-Id header for distributed tracing
- Define clear interfaces for each domain area (Users, Roles, etc.)
- Parse Problem Details responses into typed exceptions
- Implement health checks that verify backend connectivity
- Use the Authorization Service Contracts package for type-safe DTOs

### Don'ts

- Don't create HttpClient instances directly; use IHttpClientFactory
- Don't put business logic in the Repositories layer; it should only handle HTTP communication
- Don't expose HTTP-specific details (HttpResponseMessage, etc.) to the Managers layer
- Don't hardcode API endpoints; use configuration
- Don't skip error handling; always parse and throw appropriate exceptions
- Don't forget to configure timeouts; default HttpClient timeout is 100 seconds which is too long
- Don't log sensitive data like API keys or authentication tokens
