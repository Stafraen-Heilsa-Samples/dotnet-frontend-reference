# Core - Shared Infrastructure and Configuration

This folder contains the innermost layer of the Onion Architecture, housing shared infrastructure components, configuration models, providers, and cross-cutting concerns that have no external dependencies on other application layers. The Core layer defines the foundational abstractions and utilities used throughout the application.

## Place in Onion Architecture

The Core layer sits at the center of the Onion Architecture. It contains code that is shared across all other layers and has no dependencies on outer layers. This layer defines:

- Configuration models and options classes
- Provider interfaces and implementations for session and authentication
- Custom exception types
- Shared constants and enumerations
- The IServiceRegistry interface for modular dependency injection

## Relationship to Other Layers

The Core layer is referenced by all other layers in the application:

- **Managers** - Uses configuration models and providers
- **Repositories** - Uses configuration models for API client settings
- **Pages** - Uses providers for session and authentication context
- **Services** - Uses configuration and shared utilities
- **Clients** - Uses configuration and registers Core services
- **DependencyInjection** - References IServiceRegistry interface

The Core layer should never depend on any outer layer. All dependencies flow inward toward Core.

## Internal Libraries Used in This Layer

| Package | Description |
|---------|-------------|
| Directorate.Health.Library.StandardProviders | Standard C# .NET implementation of common static framework elements (DateTime, Guid, etc.) that can be injected using DI containers for testability |

## Structure

The Core folder is typically organized into subfolders by concern:

```
Core/
├── Configuration/
│   ├── Configuration.csproj           # Project file
│   ├── BaseHttpApiConfiguration.cs    # Base class for HTTP API configuration
│   ├── AuthorizationServiceConfiguration.cs  # Service-specific configuration
│   ├── PermissionsConfiguration.cs    # Permission settings
│   ├── Exceptions/                    # Custom exception types
│   │   ├── AuthenticationException.cs
│   │   ├── AuthorizationException.cs
│   │   ├── ResourceNotFoundException.cs
│   │   └── ArgumentExtendedException.cs
│   └── Interfaces/
│       └── DependencyInjection/
│           └── IServiceRegistry.cs    # Interface for modular DI registration
└── Providers/
    ├── Providers.csproj               # Project file
    ├── ServiceRegistry.cs             # DI registration for providers
    ├── Interfaces/
    │   └── Providers/
    │       ├── ISessionProvider.cs    # Session storage abstraction
    │       └── IAuthenticatedUserProvider.cs  # Current user context
    └── Providers/
        ├── SessionProvider.cs         # Session storage implementation
        └── AuthenticatedUserProvider.cs  # User context implementation
```

### Configuration Project

The Configuration project contains:

- **Options Classes** - Strongly-typed configuration models that map to appsettings.json sections using the Options pattern
- **BaseHttpApiConfiguration** - Base class for HTTP API client configuration with BaseAddress and TimeoutSec properties
- **Custom Exceptions** - Domain-specific exception types for consistent error handling across the application
- **IServiceRegistry** - Interface that defines the contract for modular service registration

### Providers Project

The Providers project contains:

- **ISessionProvider** - Generic interface for typed session storage with Get<T>, Set<T>, TryGet<T>, and Remove<T> methods
- **IAuthenticatedUserProvider** - Interface for accessing the current authenticated user's identity from HttpContext
- **SessionProvider** - Implementation that uses ASP.NET Core session with JSON serialization
- **AuthenticatedUserProvider** - Implementation that extracts user information from ClaimsPrincipal

## Do's and Don'ts

### Do's

- Keep the Core layer free of external dependencies on other application layers
- Use the Options pattern for all configuration with strongly-typed classes
- Define clear interfaces for all providers to enable unit testing
- Create specific exception types for different error scenarios
- Use the IServiceRegistry pattern for modular service registration
- Place shared constants and enumerations in the Core layer
- Document configuration options with XML comments

### Don'ts

- Don't add dependencies on Managers, Repositories, Pages, or Services layers
- Don't put business logic in the Core layer; it should only contain infrastructure concerns
- Don't use static classes for providers; use interfaces and DI for testability
- Don't hardcode configuration values; always use the Options pattern
- Don't create circular dependencies between Core projects
- Don't add UI-specific code to the Core layer
- Don't reference ASP.NET MVC or Razor-specific types in Configuration project (keep it framework-agnostic where possible)
