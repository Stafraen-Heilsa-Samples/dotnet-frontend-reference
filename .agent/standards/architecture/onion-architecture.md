# Onion Architecture

Dependency flow is strictly inward. All layers depend on Core.

## Layers
1. **Core/** - Configuration, providers, exceptions, IServiceRegistry. No external dependencies.
2. **Managers/** - Business logic, orchestration between UI and data access.
3. **Repositories/** - HTTP client implementations for backend APIs.
4. **Services/** - Cross-cutting services (FluentValidation validators).
5. **Pages/** - Razor Class Libraries organized by functional area.
6. **Clients/** - Executable web application composing all layers.

## Rules
- Pages never access Repositories directly; go through Managers
- Managers never have UI-specific logic
- Core never depends on outer layers
- Each layer has its own `ServiceRegistry.cs` implementing `IServiceRegistry`
- Consume backend API contracts via published NuGet packages, never duplicate types
