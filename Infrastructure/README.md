# Infrastructure

The Infrastructure folder contains internal library projects that provide cross-cutting functionality used across the frontend application. In the Onion Architecture, this layer sits in the outer Infrastructure ring and provides concrete implementations of shared utilities that are specific to this application but not part of the core business logic or UI presentation.

This folder is used for application-specific library code that doesn't fit into the standard Directorate.Health.Library.* packages but needs to be shared across multiple projects within the frontend solution. Common examples include custom UI helper utilities, application-specific middleware extensions, specialized HTTP client wrappers, or enhanced logging providers tailored to the application's needs.

## Relationship to Other Layers

Infrastructure projects in a frontend application are referenced by other layers as needed, typically by Clients (for the main web application entry point), Pages (for specialized UI utilities), and Managers (for cross-cutting utilities). They should not contain business logic and should not depend on the Managers, Pages, or Services layers.

The Infrastructure layer provides utilities that support the application but are not part of the core domain or UI presentation. These utilities are typically stateless and can be used across multiple projects within the solution. In the context of ASP.NET Razor frontend applications, Infrastructure projects might provide enhanced tag helpers, custom middleware for request processing, or specialized providers that wrap external services.

## Internal Libraries Used in This Layer

Infrastructure projects may reference the standard Directorate.Health.Library.* packages as needed for their implementation. The following packages are commonly used in frontend applications and may be relevant when building Infrastructure components:

| Package | Description |
|---------|-------------|
| Directorate.Health.Library.AspMiddleware | Standard ASP.NET middleware implementations for request/response processing in web applications |
| Directorate.Health.Library.AspRclExtensions | Helpers for HTMX and RCL/Razor implementations for .NET Razor or MVC projects |
| Directorate.Health.Library.StandardProviders | Standard implementations of common static framework elements for dependency injection |
| Directorate.Health.Library.HttpExtensions | Standard ASP.NET HTTP extension logic including retry policies and resilience patterns |
| Directorate.Health.Library.Serilog | Standardized Serilog and Coralogix logging configuration for structured logging |

## Structure

The Infrastructure folder may contain one or more library projects, each focused on a specific cross-cutting concern. Each infrastructure project typically follows this structure:

**Interfaces/** contains contracts for the utilities provided by the library. Interfaces enable dependency injection and testability, allowing other layers to depend on abstractions rather than concrete implementations.

**Implementations/** contains the concrete implementations of the interfaces. These implementations may wrap third-party libraries or provide application-specific functionality.

**Extensions/** (optional) contains extension methods that simplify the use of the infrastructure components, such as IServiceCollection extensions for registration or IApplicationBuilder extensions for middleware configuration.

**ServiceRegistry.cs** registers services with the dependency injection container if the library needs to be registered during application startup. This follows the ServiceRegistry pattern used throughout the solution.

### When to Use Infrastructure

Use the Infrastructure folder when you need to:

- Create application-specific utilities that don't fit into the standard library packages
- Wrap third-party libraries with application-specific interfaces for dependency injection
- Share code between multiple projects within the solution that doesn't belong in Core
- Implement cross-cutting concerns that are specific to this frontend application
- Create custom tag helpers or Razor components that provide specialized functionality
- Build application-specific middleware that extends the standard middleware pipeline

### When Not to Use Infrastructure

Do not use the Infrastructure folder for:

- Business logic (belongs in Managers)
- External API access code (belongs in Repositories)
- UI pages or components (belongs in Pages)
- Shared contracts, DTOs, or configuration (belongs in Core)
- Utilities that could be useful across multiple applications (should be a separate Directorate.Health.Library.* package)

## Do's and Don'ts

### Do's

- Keep infrastructure projects focused on specific cross-cutting concerns
- Define interfaces for all public functionality to enable dependency injection
- Include a ServiceRegistry.cs if the library needs to register services
- Document the purpose and usage of each infrastructure project
- Consider whether the functionality should be a separate library package if it could be useful across multiple applications
- Follow the naming convention Digital.Health.[ApplicationName].Infrastructure.[ProjectName] for assembly names
- Write unit tests for infrastructure components to ensure reliability

### Don'ts

- Do not include business logic in infrastructure projects
- Do not create dependencies on Managers, Pages, or Services layers
- Do not duplicate functionality that already exists in Directorate.Health.Library.* packages
- Do not create infrastructure projects for code that belongs in Core
- Do not skip interface definitions; they are essential for testability
- Do not include UI-specific code such as Razor views or pages in infrastructure projects
- Do not create tight coupling to specific external services; use abstractions instead
