# DependencyInjection - Service Registration

This folder contains the central dependency injection configuration that wires together all services from the various layers of the application. In the Onion Architecture, this layer serves as the composition root helper that discovers and invokes all ServiceRegistry implementations across the solution.

## Place in Onion Architecture

The DependencyInjection layer is an infrastructure concern that sits alongside the Clients layer at the outermost ring of the Onion Architecture. It provides a centralized mechanism for registering all services in the dependency injection container without requiring the Clients layer to have direct knowledge of every service implementation.

This layer is responsible for:

- Discovering all IServiceRegistry implementations via reflection
- Invoking each ServiceRegistry to register its services
- Providing extension methods for the IServiceCollection

## Relationship to Other Layers

The DependencyInjection layer has the following relationships:

- **Core** - References the IServiceRegistry interface definition
- **Clients** - Called by Program.cs to register all services
- **All Other Layers** - Discovers and invokes their ServiceRegistry implementations

Each layer (Core, Repositories, Managers, Pages, Services) contains its own ServiceRegistry class that implements IServiceRegistry. The DependencyInjection layer discovers these implementations and invokes them during application startup.

## Internal Libraries Used in This Layer

This layer typically does not use any Directorate.Health.* packages directly. It references the Core layer for the IServiceRegistry interface and uses standard Microsoft.Extensions.DependencyInjection packages.

## Structure

The DependencyInjection folder contains a single project:

```
DependencyInjection/
└── DependencyInjection/
    ├── DependencyInjection.csproj    # Project file
    └── ServiceCollectionExtensions.cs # Extension methods for IServiceCollection
```

### ServiceCollectionExtensions.cs

This file provides extension methods that discover and invoke all ServiceRegistry implementations:

```csharp
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddServiceRegistries(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        // Get all assemblies in the application
        var assemblies = AppDomain.CurrentDomain.GetAssemblies()
            .Where(a => a.FullName?.StartsWith("Directorate.Health") == true);

        // Find all types that implement IServiceRegistry
        var registryTypes = assemblies
            .SelectMany(a => a.GetTypes())
            .Where(t => typeof(IServiceRegistry).IsAssignableFrom(t) && !t.IsInterface);

        // Create instances and invoke Register method
        foreach (var registryType in registryTypes)
        {
            var registry = (IServiceRegistry)Activator.CreateInstance(registryType)!;
            registry.Register(services, configuration);
        }

        return services;
    }
}
```

### ServiceRegistry Pattern

Each layer implements the IServiceRegistry interface:

```csharp
public interface IServiceRegistry
{
    void Register(IServiceCollection services, IConfiguration configuration);
}
```

Example ServiceRegistry implementation in the Managers layer:

```csharp
public class ServiceRegistry : IServiceRegistry
{
    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddTransient<IUserManager, UserManager>();
        services.AddTransient<IRoleManager, RoleManager>();
        services.AddTransient<IApplicationManager, ApplicationManager>();
        // ... more registrations
    }
}
```

## Do's and Don'ts

### Do's

- Use the ServiceRegistry pattern for modular, discoverable service registration
- Keep each layer's ServiceRegistry focused on registering only that layer's services
- Use appropriate service lifetimes (Transient, Scoped, Singleton) based on the service's requirements
- Register interfaces with their implementations for loose coupling
- Use the Options pattern for configuration binding in ServiceRegistry implementations
- Document any special registration requirements or ordering dependencies

### Don'ts

- Don't put business logic in the DependencyInjection layer
- Don't register services directly in Program.cs; use the ServiceRegistry pattern
- Don't create circular dependencies between ServiceRegistry implementations
- Don't use Singleton lifetime for services that depend on scoped services (like HttpContext)
- Don't forget to register health checks and other infrastructure services
- Don't hardcode configuration values; use IConfiguration and the Options pattern
