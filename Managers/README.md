# Managers - Business Logic Layer

This folder contains the business logic layer of the application, which orchestrates operations between the UI (Pages) layer and the data access layer. In the Onion Architecture, Managers encapsulate domain-specific business rules, validation logic, and data transformation while keeping the UI and data access layers clean and focused on their respective concerns.

## Place in Onion Architecture

The Managers layer sits between the Core layer and the outer layers (Pages, Repositories) in the Onion Architecture. It contains the application's business logic and coordinates between the presentation layer and data access layer.

This layer is responsible for:

- Implementing business rules and validation logic
- Orchestrating calls to multiple data access services
- Transforming data between UI models and API contracts
- Populating audit fields (CreatedBy, UpdatedBy) from the authenticated user context
- Handling cross-cutting concerns like caching and logging

## Relationship to Other Layers

The Managers layer has the following relationships:

- **Core** - Uses configuration models, providers (IAuthenticatedUserProvider, ISessionProvider), and custom exceptions
- **Repositories** - Calls API access interfaces to communicate with backend services
- **Pages** - Provides interfaces that Pages use to perform business operations
- **DependencyInjection** - Contains ServiceRegistry for registering Manager services

The Managers layer should not depend on the Pages or Clients layers. It provides interfaces that are consumed by the Pages layer.

## Internal Libraries Used in This Layer

| Package                                      | Description                                                                                                                        |
|----------------------------------------------|------------------------------------------------------------------------------------------------------------------------------------|
| Directorate.Health.Library.StandardProviders | Standard providers for DateTime, Guid, etc. that can be injected for testability                                                   |
| *.Contracts                                  | Public API contracts (DTOs) for the backend service (published Contract assembly), providing type-safe request and response models |

## Structure

The Managers folder is typically organized by domain area:

```
Managers/
├── AuthManager/
│   ├── AuthManager.csproj              # Project file
│   ├── ServiceRegistry.cs              # DI registration
│   ├── Interfaces/
│   │   ├── IUserManager.cs             # User operations interface
│   │   ├── IRoleManager.cs             # Role operations interface
│   │   ├── IApplicationManager.cs      # Application operations interface
│   │   ├── IInstitutionManager.cs      # Institution operations interface
│   │   └── ITokenExchangeManager.cs    # Token exchange operations interface
│   ├── UserManager.cs                  # User business logic
│   ├── RoleManager.cs                  # Role business logic
│   ├── ApplicationManager.cs           # Application business logic
│   ├── InstitutionManager.cs           # Institution business logic
│   └── TokenExchangeManager.cs         # Token exchange business logic
└── ApikeyManager/
    ├── ApikeyManager.csproj            # Project file
    ├── ServiceRegistry.cs              # DI registration
    ├── Interfaces/
    │   ├── IApikeySearchManager.cs     # Read operations (CQRS Query)
    │   ├── IApikeyEditorManager.cs     # Write operations (CQRS Command)
    │   ├── IApikeyScopeManager.cs      # Scope operations
    │   └── IApikeySettingManager.cs    # Setting operations
    ├── ApikeySearchManager.cs          # API key read operations
    ├── ApikeyEditorManager.cs          # API key write operations
    ├── ApikeyScopeManager.cs           # Scope business logic
    └── ApikeySettingManager.cs         # Setting business logic
```

### CQRS Pattern

For complex domains, consider using the CQRS (Command Query Responsibility Segregation) pattern:

- **SearchManager** - Handles all read operations (queries)
- **EditorManager** - Handles all write operations (commands)

This separation allows different authorization rules and optimization strategies for reads vs. writes.

### Manager Implementation Pattern

```csharp
public class UserManager : IUserManager
{
    private readonly IUserApiAccess _userApiAccess;
    private readonly IAuthenticatedUserProvider _authenticatedUserProvider;

    public UserManager(
        IUserApiAccess userApiAccess,
        IAuthenticatedUserProvider authenticatedUserProvider)
    {
        _userApiAccess = userApiAccess;
        _authenticatedUserProvider = authenticatedUserProvider;
    }

    public async Task<User?> UpdateUserAsync(User user, UserRole[] roles)
    {
        // Get current user for audit trail
        var currentUser = _authenticatedUserProvider.UserName;

        // Business logic: Normalize institution IDs
        foreach (var role in roles.Where(r => r.InstitutionId == 0))
        {
            role.InstitutionId = null; // UI uses 0, backend expects null
        }

        // Call data access layer
        return await _userApiAccess.UpdateUserAsync(
            user.Id,
            user.NationalId,
            user.FullName,
            user.Email,
            user.Enabled,
            currentUser,
            roles);
    }
}
```

## Do's and Don'ts

### Do's

- Keep business logic in the Managers layer, not in Pages or Repositories
- Use dependency injection for all dependencies
- Implement the IAuthenticatedUserProvider to automatically populate audit fields
- Define clear interfaces for each Manager to enable unit testing
- Use the CQRS pattern for complex domains with different read/write requirements
- Handle data transformation between UI models and API contracts
- Validate business rules before calling the data access layer
- Log important business operations for auditing

### Don'ts

- Don't put UI-specific code (Razor, HTMX) in the Managers layer
- Don't call HTTP clients directly; use the Repositories layer interfaces
- Don't expose data access implementation details to the Pages layer
- Don't skip audit field population; always use IAuthenticatedUserProvider
- Don't put validation logic in multiple places; centralize it in Managers
- Don't create circular dependencies between Manager projects
- Don't hardcode business rules; use configuration where appropriate
