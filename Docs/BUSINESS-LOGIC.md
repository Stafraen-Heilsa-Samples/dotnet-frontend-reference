# Business Logic Layer

This document explains the Managers layer, which encapsulates business rules and orchestrates data access operations in the Authorization UI Web application.

## Overview

The Managers layer sits between the UI layer and the Data Access layer. It is responsible for implementing business logic, coordinating data access operations, and providing a clean API for the UI layer to consume.

The layer is organized into two main projects:

- **AuthManager** - Handles authorization domain logic (Users, Roles, Applications, Institutions)
- **ApikeyManager** - Handles API key domain logic (API Keys, Scopes, Settings)

## AuthManager

The AuthManager project provides business logic for the authorization domain. It is located at `Managers/AuthManager/`.

### IUserManager

The `IUserManager` interface defines operations for user management:

```csharp
public interface IUserManager
{
    Task<IEnumerable<User>> GetUsersAsync();
    Task<User?> GetUserAsync(int id);
    Task<IEnumerable<User>> SearchUsersAsync(string searchTerm);
    Task<User> CreateUserAsync(User user);
    Task<User> UpdateUserAsync(User user);
    Task DeleteUserAsync(int id);
}
```

The `UserManager` implementation coordinates with `IUserApiAccess` to perform these operations. It may also perform validation, transformation, or business rule enforcement before calling the data access layer.

### IRoleManager

The `IRoleManager` interface defines operations for role management:

```csharp
public interface IRoleManager
{
    Task<IEnumerable<Role>> GetRolesAsync();
    Task<Role?> GetRoleAsync(int id);
    Task<Role> CreateRoleAsync(Role role);
    Task<Role> UpdateRoleAsync(Role role);
    Task DeleteRoleAsync(int id);
}
```

Roles define access permissions that can be assigned to users. The `RoleManager` implementation manages the lifecycle of roles.

### IApplicationManager

The `IApplicationManager` interface defines operations for application management:

```csharp
public interface IApplicationManager
{
    Task<IEnumerable<Application>> GetApplicationsAsync();
    Task<Application?> GetApplicationAsync(int id);
    Task<Application> CreateApplicationAsync(Application application);
    Task<Application> UpdateApplicationAsync(Application application);
    Task DeleteApplicationAsync(int id);
}
```

Applications represent the systems that users can access. Each user-role assignment is scoped to a specific application.

### IInstitutionManager

The `IInstitutionManager` interface defines operations for institution management:

```csharp
public interface IInstitutionManager
{
    Task<IEnumerable<Institution>> GetInstitutionsAsync();
    Task<Institution?> GetInstitutionAsync(int id);
    Task<Institution> CreateInstitutionAsync(Institution institution);
    Task<Institution> UpdateInstitutionAsync(Institution institution);
    Task DeleteInstitutionAsync(int id);
}
```

Institutions represent organizational units. User-role assignments can optionally be scoped to a specific institution.

### ITokenExchangeManager

The `ITokenExchangeManager` interface defines operations for token exchange configuration:

```csharp
public interface ITokenExchangeManager
{
    Task<TokenExchange[]> GetTokenExchangesAsync();
    Task<TokenExchange?> GetTokenExchangeAsync(long tokenExchangeId);
    Task<TokenExchange?> UpdateTokenExchangeEnabledStateAsync(long tokenExchangeId, bool enabled);
    Task<TokenExchange?> CreateTokenExchangeAsync(string name, string? description, 
        TokenExchangeType exchangeType, string? jwksUrl, string? jwtIssuer, 
        int? jwksRetentionHours, string? jwtNationalIdClaimName, long[]? applicationIds);
    Task<TokenExchange?> UpdateTokenExchangeAsync(long exchangeId, string? name, 
        string? description, TokenExchangeType? exchangeType, bool? enabled, 
        string? jwksUrl, string? jwtIssuer, int? jwksRetentionHours, 
        string? jwtNationalIdClaimName, long[]? applicationIds);
}
```

Token exchange configurations define how external identity provider tokens can be exchanged for local access tokens. The manager automatically populates audit fields (CreatedBy, UpdatedBy) using the current authenticated user from `IAuthenticatedUserProvider`.

When creating or updating token exchanges, the `applicationIds` parameter defines which applications will accept tokens from the external provider. This array completely replaces any existing application associations; passing `null` is treated as an empty array, which will clear all associations. Callers must always provide the complete desired set of application IDs.

### Service Registration

The `ServiceRegistry` class registers all AuthManager services with the dependency injection container:

```csharp
public class ServiceRegistry : IServiceRegistry
{
    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddTransient<IUserManager, UserManager>();
        services.AddTransient<IRoleManager, RoleManager>();
        services.AddTransient<IApplicationManager, ApplicationManager>();
        services.AddTransient<IInstitutionManager, InstitutionManager>();
        services.AddTransient<ITokenExchangeManager, TokenExchangeManager>();
    }
}
```

## ApikeyManager

The ApikeyManager project provides business logic for the API key domain. It is located at `Managers/ApikeyManager/`.

The ApikeyManager uses a CQRS-inspired pattern, separating read operations (Search) from write operations (Editor). This separation allows for different optimization strategies and clearer intent.

### IApikeySearchManager

The `IApikeySearchManager` interface defines read operations for API keys:

```csharp
public interface IApikeySearchManager
{
    Task<IEnumerable<Apikey>> GetApikeysAsync();
    Task<Apikey?> GetApikeyAsync(int id);
    Task<IEnumerable<Apikey>> SearchApikeysAsync(string searchTerm);
    Task<Apikey?> FindApikeyByPrefixAsync(string prefix);
}
```

The search manager focuses on querying and retrieving API key data without modifying it.

### IApikeyEditorManager

The `IApikeyEditorManager` interface defines write operations for API keys:

```csharp
public interface IApikeyEditorManager
{
    Task<Apikey> CreateApikeyAsync(NewApikeyRequest request);
    Task<Apikey> UpdateApikeyAsync(Apikey apikey);
    Task DeleteApikeyAsync(int id);
    Task<Apikey> RegenerateApikeyAsync(int id);
}
```

The editor manager handles creating, updating, and deleting API keys. The `CreateApikeyAsync` method takes a `NewApikeyRequest` containing the Authority, Environment, and SystemName triplet that generates a unique API key.

### IApikeyScopeManager

The `IApikeyScopeManager` interface defines operations for managing API key scopes:

```csharp
public interface IApikeyScopeManager
{
    Task<IEnumerable<ScopeType>> GetScopeTypesAsync();
    Task<IEnumerable<ApikeyScope>> GetApikeyScopesAsync(int apikeyId);
    Task UpdateApikeyScopesAsync(int apikeyId, IEnumerable<int> scopeTypeIds);
}
```

Scopes define what operations an API key can perform. The scope manager allows retrieving available scope types and managing which scopes are assigned to a specific API key.

### IApikeySettingManager

The `IApikeySettingManager` interface defines operations for managing API key settings:

```csharp
public interface IApikeySettingManager
{
    Task<IEnumerable<SettingType>> GetSettingTypesAsync();
    Task<IEnumerable<ApikeySetting>> GetApikeySettingsAsync(int apikeyId);
    Task UpdateApikeySettingsAsync(int apikeyId, IEnumerable<ApikeySetting> settings);
}
```

Settings are key-value pairs that configure API key behavior. The setting manager allows retrieving available setting types and managing the settings for a specific API key.

### Service Registration

The `ServiceRegistry` class registers all ApikeyManager services:

```csharp
public class ServiceRegistry : IServiceRegistry
{
    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddTransient<IApikeySearchManager, ApikeySearchManager>();
        services.AddTransient<IApikeyEditorManager, ApikeyEditorManager>();
        services.AddTransient<IApikeyScopeManager, ApikeyScopeManager>();
        services.AddTransient<IApikeySettingManager, ApikeySettingManager>();
    }
}
```

## Design Patterns

### Dependency Injection

All managers are registered as transient services and receive their dependencies through constructor injection. This enables easy testing with mock dependencies.

```csharp
public class UserManager : IUserManager
{
    private readonly IUserApiAccess _userApiAccess;
    private readonly ILogger<UserManager> _logger;

    public UserManager(IUserApiAccess userApiAccess, ILogger<UserManager> logger)
    {
        _userApiAccess = userApiAccess;
        _logger = logger;
    }
}
```

### Interface Segregation

Each manager has a focused interface that defines only the operations relevant to its domain. This follows the Interface Segregation Principle and makes the code easier to understand and test.

### CQRS-Inspired Separation

The ApikeyManager separates read and write operations into different interfaces (Search vs Editor). This pattern:

- Makes intent clearer (reading vs modifying)
- Allows different optimization strategies
- Simplifies testing by separating concerns
- Enables different authorization rules for reads vs writes

### Async/Await Pattern

All manager methods are asynchronous, using the `async/await` pattern. This ensures the application remains responsive while waiting for I/O operations like HTTP requests to the backend API.

## Error Handling

Managers handle errors from the data access layer and may throw domain-specific exceptions:

```csharp
public async Task<User> GetUserAsync(int id)
{
    var user = await _userApiAccess.GetUserAsync(id);
    if (user == null)
    {
        throw new ResourceNotFoundException($"User with id {id} not found");
    }
    return user;
}
```

The `ResourceNotFoundException` is caught by the exception handler middleware and converted to an appropriate HTTP response.

## Logging

Managers use structured logging via `ILogger<T>` to record important operations and errors:

```csharp
public async Task<User> CreateUserAsync(User user)
{
    _logger.LogInformation("Creating user with email {Email}", user.Email);
    
    var createdUser = await _userApiAccess.CreateUserAsync(user);
    
    _logger.LogInformation("Created user {UserId} with email {Email}", 
        createdUser.Id, createdUser.Email);
    
    return createdUser;
}
```

## Testing

Managers are designed for testability. Unit tests can mock the data access interfaces to test business logic in isolation:

```csharp
[Fact]
public async Task GetUserAsync_WhenUserExists_ReturnsUser()
{
    // Arrange
    var mockApiAccess = new Mock<IUserApiAccess>();
    mockApiAccess.Setup(x => x.GetUserAsync(1))
        .ReturnsAsync(new User { Id = 1, Email = "test@example.com" });
    
    var manager = new UserManager(mockApiAccess.Object, Mock.Of<ILogger<UserManager>>());
    
    // Act
    var result = await manager.GetUserAsync(1);
    
    // Assert
    result.Should().NotBeNull();
    result.Email.Should().Be("test@example.com");
}
```

## Integration with UI Layer

The UI layer (Razor Pages) injects manager interfaces and calls their methods:

```csharp
public class ViewUserModel : PageModel
{
    private readonly IUserManager _userManager;
    private readonly IRoleManager _roleManager;
    private readonly IApplicationManager _applicationManager;
    private readonly IInstitutionManager _institutionManager;

    public ViewUserModel(
        IUserManager userManager,
        IRoleManager roleManager,
        IApplicationManager applicationManager,
        IInstitutionManager institutionManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _applicationManager = applicationManager;
        _institutionManager = institutionManager;
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var user = await _userManager.GetUserAsync(id);
        var roles = await _roleManager.GetRolesAsync();
        var applications = await _applicationManager.GetApplicationsAsync();
        var institutions = await _institutionManager.GetInstitutionsAsync();
        
        // Build view model and return page
    }
}
```

## Integration with Data Access Layer

Managers call data access interfaces to communicate with the backend API:

```csharp
public async Task<User> UpdateUserAsync(User user)
{
    // Business logic validation
    if (string.IsNullOrWhiteSpace(user.Email))
    {
        throw new ValidationException("Email is required");
    }
    
    // Call data access layer
    return await _userApiAccess.UpdateUserAsync(user);
}
```

The data access layer handles HTTP communication, serialization, and error handling for API calls.
