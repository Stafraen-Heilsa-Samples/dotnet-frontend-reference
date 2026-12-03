# Service Registry Pattern

Every project registers services via `IServiceRegistry` from `Digital.Health.Library.DependencyInjection.Abstractions`.

## Interface
```csharp
public interface IServiceRegistry
{
    void Register(IServiceCollection services, IConfiguration configuration);
}
```

## Per-Project Implementation
```csharp
public class ServiceRegistry : IServiceRegistry
{
    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddTransient<IYourManager, YourManager>();
    }
}
```

## Auto-Discovery
```csharp
builder.Services.AddServiceRegistries(builder.Configuration);
```

## Validator Registration
```csharp
services.AddValidatorsFromAssemblyContaining<CreateUserRequestValidator>();
```

## Service Lifetimes
- **Transient** - default (Managers, Repositories)
- **Scoped** - request-specific state
- **Singleton** - HttpClient factories

## Rules
- Every project must have a `ServiceRegistry.cs`
- Never register services directly in Program.cs
- Use Options pattern for configuration binding
