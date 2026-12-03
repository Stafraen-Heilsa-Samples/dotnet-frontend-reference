# Services - Cross-Cutting Services

This folder contains cross-cutting services that provide functionality used across multiple layers of the application. In the Onion Architecture, these services typically include validators, formatters, and other utilities that don't fit neatly into the Managers or Repositories layers.

## Place in Onion Architecture

The Services layer sits alongside the Managers layer in the Onion Architecture. It contains services that provide cross-cutting functionality that may be used by multiple layers. Unlike Managers, which contain domain-specific business logic, Services contain more generic, reusable functionality.

This layer is responsible for:

- Validation services using FluentValidation
- Formatting and transformation utilities
- Cross-cutting concerns that span multiple domains

## Relationship to Other Layers

The Services layer has the following relationships:

- **Core** - Uses configuration models and shared utilities
- **Pages** - Validators are used by Razor Pages for request validation
- **Managers** - May use validation services for business rule validation
- **DependencyInjection** - Contains ServiceRegistry for registering Service classes

The Services layer should not depend on Repositories or Pages layers directly.

## Internal Libraries Used in This Layer

| Package | Description |
|---------|-------------|
| FluentValidation.AspNetCore | Declarative validation library for .NET that provides a fluent interface for building validation rules |

## Structure

The Services folder is typically organized by service type:

```
Services/
└── Validators/
    ├── Validators.csproj               # Project file
    ├── ServiceRegistry.cs              # DI registration
    ├── Users/
    │   ├── CreateUserRequestValidator.cs
    │   └── UpdateUserRequestValidator.cs
    ├── Roles/
    │   ├── CreateRoleRequestValidator.cs
    │   └── UpdateRoleRequestValidator.cs
    └── Apikeys/
        ├── CreateApikeyRequestValidator.cs
        └── UpdateApikeyRequestValidator.cs
```

### FluentValidation Pattern

Validators are implemented using FluentValidation:

```csharp
public class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserRequestValidator()
    {
        RuleFor(x => x.NationalId)
            .NotEmpty()
            .WithMessage("National ID is required")
            .Length(10)
            .WithMessage("National ID must be exactly 10 characters");

        RuleFor(x => x.FullName)
            .NotEmpty()
            .WithMessage("Full name is required")
            .MaximumLength(200)
            .WithMessage("Full name cannot exceed 200 characters");

        RuleFor(x => x.Email)
            .EmailAddress()
            .When(x => !string.IsNullOrEmpty(x.Email))
            .WithMessage("Invalid email address format");
    }
}
```

### ServiceRegistry

The ServiceRegistry registers all validators with the DI container:

```csharp
public class ServiceRegistry : IServiceRegistry
{
    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddValidatorsFromAssemblyContaining<CreateUserRequestValidator>();
    }
}
```

## Do's and Don'ts

### Do's

- Use FluentValidation for declarative validation rules
- Organize validators by domain area (Users, Roles, Apikeys)
- Register validators using `AddValidatorsFromAssemblyContaining<T>()`
- Create separate validators for Create and Update operations when rules differ
- Use `.When()` conditions for optional field validation
- Provide clear, user-friendly error messages
- Validate at the UI layer to provide immediate feedback

### Don'ts

- Don't put business logic in validators; they should only validate input format and constraints
- Don't duplicate validation logic; create reusable validation rules
- Don't skip server-side validation even if client-side validation exists
- Don't hardcode error messages; consider using localization
- Don't create validators for internal DTOs; only validate external input
- Don't forget to register validators in the ServiceRegistry
