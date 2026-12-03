# Data Access Layer

This document describes the HTTP client implementations for communicating with the external Authorization Service API, including the internal library patterns used for resilient HTTP communication.

## Overview

The Data Access layer is located at `Repositories/AuthorizationServiceApiAccess/` and provides HTTP client implementations for all API operations. It abstracts the details of HTTP communication, serialization, and error handling from the upper layers.

The layer uses the standard `IHttpClientFactory` pattern ([Official Docs](https://learn.microsoft.com/aspnet/core/fundamentals/http-requests)) with organization-specific extensions from `Directorate.Health.Library.*` packages that add retry handling, header propagation, and enhanced error handling.

## HTTP Client Configuration Pipeline

All HTTP requests to `auth-service` go through a configured pipeline that provides resilience and observability:

![HTTP Client Flow](img/http-client-flow.png)

The pipeline consists of three key components from internal libraries:

1. **AddHttpClientWithPropagation** (`Library.AspMiddleware`) - Configures the HTTP client with header propagation and DNS caching
2. **AddRetryHandling** (`Library.HttpExtensions`) - Adds Polly-based retry with jittered exponential backoff
3. **EnsureSuccessAsync** (`Library.HttpExtensions`) - Validates responses and parses RFC 7807 ProblemDetails on errors

## Project Structure

```
Repositories/AuthorizationServiceApiAccess/
├── Auth/                           # Authorization domain APIs
│   ├── Interfaces/
│   │   ├── IUserApiAccess.cs
│   │   ├── IRoleApiAccess.cs
│   │   ├── IApplicationApiAccess.cs
│   │   ├── IInstitutionApiAccess.cs
│   │   └── ITokenExchangeApiAccess.cs
│   ├── UserApiAccess.cs
│   ├── RoleApiAccess.cs
│   ├── ApplicationApiAccess.cs
│   ├── InstitutionApiAccess.cs
│   └── TokenExchangeApiAccess.cs
│
├── Apikeys/                        # API key domain APIs
│   ├── Interfaces/
│   │   ├── IApikeyApiAccess.cs
│   │   ├── IApikeyScopeApiAccess.cs
│   │   └── IApikeySettingsApiAccess.cs
│   ├── ApikeyApiAccess.cs
│   ├── ApikeyScopeApiAccess.cs
│   └── ApikeySettingsApiAccess.cs
│
├── HealthChecks/
│   └── AuthorizationApiHealthCheck.cs
│
├── Constants.cs
├── ServiceRegistry.cs
└── AuthorizationServiceApiAccess.csproj
```

## API Access Interfaces

### Auth Domain

**IUserApiAccess** provides operations for user management:

```csharp
public interface IUserApiAccess
{
    Task<IEnumerable<User>> GetUsersAsync();
    Task<User?> GetUserAsync(int id);
    Task<IEnumerable<User>> SearchUsersAsync(string searchTerm);
    Task<User> CreateUserAsync(User user);
    Task<User> UpdateUserAsync(User user);
    Task DeleteUserAsync(int id);
}
```

**IRoleApiAccess** provides operations for role management:

```csharp
public interface IRoleApiAccess
{
    Task<IEnumerable<Role>> GetRolesAsync();
    Task<Role?> GetRoleAsync(int id);
    Task<Role> CreateRoleAsync(Role role);
    Task<Role> UpdateRoleAsync(Role role);
    Task DeleteRoleAsync(int id);
}
```

**IApplicationApiAccess** provides operations for application management:

```csharp
public interface IApplicationApiAccess
{
    Task<IEnumerable<Application>> GetApplicationsAsync();
    Task<Application?> GetApplicationAsync(int id);
    Task<Application> CreateApplicationAsync(Application application);
    Task<Application> UpdateApplicationAsync(Application application);
    Task DeleteApplicationAsync(int id);
}
```

**IInstitutionApiAccess** provides operations for institution management:

```csharp
public interface IInstitutionApiAccess
{
    Task<IEnumerable<Institution>> GetInstitutionsAsync();
    Task<Institution?> GetInstitutionAsync(int id);
    Task<Institution> CreateInstitutionAsync(Institution institution);
    Task<Institution> UpdateInstitutionAsync(Institution institution);
    Task DeleteInstitutionAsync(int id);
}
```

**ITokenExchangeApiAccess** provides operations for token exchange configuration:

```csharp
public interface ITokenExchangeApiAccess
{
    Task<IEnumerable<TokenExchangeConfig>> GetTokenExchangeConfigsAsync();
    Task<TokenExchangeConfig?> GetTokenExchangeConfigAsync(int id);
    Task<TokenExchangeConfig> CreateTokenExchangeConfigAsync(TokenExchangeConfig config);
    Task<TokenExchangeConfig> UpdateTokenExchangeConfigAsync(TokenExchangeConfig config);
    Task DeleteTokenExchangeConfigAsync(int id);
}
```

### Apikeys Domain

**IApikeyApiAccess** provides operations for API key management:

```csharp
public interface IApikeyApiAccess
{
    Task<IEnumerable<Apikey>> GetApikeysAsync();
    Task<Apikey?> GetApikeyAsync(int id);
    Task<IEnumerable<Apikey>> SearchApikeysAsync(string searchTerm);
    Task<Apikey> CreateApikeyAsync(CreateApikeyRequest request);
    Task<Apikey> UpdateApikeyAsync(Apikey apikey);
    Task DeleteApikeyAsync(int id);
}
```

**IApikeyScopeApiAccess** provides operations for scope management:

```csharp
public interface IApikeyScopeApiAccess
{
    Task<IEnumerable<ScopeType>> GetScopeTypesAsync();
    Task<IEnumerable<ApikeyScope>> GetApikeyScopesAsync(int apikeyId);
    Task UpdateApikeyScopesAsync(int apikeyId, IEnumerable<int> scopeTypeIds);
}
```

**IApikeySettingsApiAccess** provides operations for settings management:

```csharp
public interface IApikeySettingsApiAccess
{
    Task<IEnumerable<SettingType>> GetSettingTypesAsync();
    Task<IEnumerable<ApikeySetting>> GetApikeySettingsAsync(int apikeyId);
    Task UpdateApikeySettingsAsync(int apikeyId, IEnumerable<ApikeySetting> settings);
}
```

## Implementation Pattern

All API access implementations follow a consistent pattern:

```csharp
public class UserApiAccess : IUserApiAccess
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<UserApiAccess> _logger;

    public UserApiAccess(
        IHttpClientFactory httpClientFactory,
        ILogger<UserApiAccess> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<IEnumerable<User>> GetUsersAsync()
    {
        var client = _httpClientFactory.CreateClient(Constants.HttpClientName);
        
        var response = await client.GetAsync("api/authorizations/users");
        await response.EnsureSuccessAsync();
        
        var users = await response.Content.ReadFromJsonAsync<IEnumerable<User>>();
        return users ?? Enumerable.Empty<User>();
    }

    public async Task<User> CreateUserAsync(User user)
    {
        var client = _httpClientFactory.CreateClient(Constants.HttpClientName);
        
        var response = await client.PostAsJsonAsync("api/authorizations/users", user);
        await response.EnsureSuccessAsync();
        
        var createdUser = await response.Content.ReadFromJsonAsync<User>();
        return createdUser ?? throw new ResourceNotFoundException("Failed to create user");
    }
}
```

### Key Patterns

**Named HttpClient**: All implementations use a named HttpClient obtained from `IHttpClientFactory`. The client name is defined in `Constants.HttpClientName`.

**EnsureSuccessAsync**: The `EnsureSuccessAsync()` extension method from `Directorate.Health.Library.HttpExtensions` verifies successful HTTP responses before deserialization.

**JSON Serialization**: The implementations use `System.Text.Json` for serialization via `ReadFromJsonAsync` and `PostAsJsonAsync` extension methods.

**Null Handling**: Methods handle null responses appropriately, either returning empty collections or throwing `ResourceNotFoundException`.

## HTTP Client Configuration

The HTTP client is configured in `ServiceRegistry.cs` using internal library extensions instead of the standard `services.AddHttpClient()`:

```csharp
public class ServiceRegistry : IServiceRegistry
{
    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        // Configure named HttpClient with internal library extensions
        services.AddHttpClientWithPropagation(
            Constants.HttpClientName,
            (provider, client) =>
            {
                var config = provider.GetService<IOptions<AuthorizationServiceConfiguration>>()?.Value;
                if (config == null)
                {
                    throw new InvalidOperationException(
                        "Could not locate the Authorization service API configuration");
                }

                // Ensure base address has trailing slash
                var baseAddress = config.BaseAddress.Trim();
                client.BaseAddress = new Uri(
                    baseAddress.EndsWith('/') ? baseAddress : $"{baseAddress}/");

                client.Timeout = TimeSpan.FromSeconds(config.TimeoutSec);
                
                if (!string.IsNullOrWhiteSpace(config.Authorization))
                {
                    client.DefaultRequestHeaders.Add("Authorization", config.Authorization);
                }
            })
            .AddRetryHandling();
    }
}
```

### AddHttpClientWithPropagation (Internal Library)

This extension from `Directorate.Health.Library.AspMiddleware` replaces the standard `services.AddHttpClient()`. It configures:

```csharp
// From Library.AspMiddleware/HttpClient/HttpClientRegistrationExtensions.cs
public static IHttpClientBuilder AddHttpClientWithPropagation(
    this IServiceCollection services, 
    string name, 
    Action<IServiceProvider, HttpClient> configureClient)
{
    return services.AddHttpClient(name, configureClient)
        .AddHeaderPropagation()  // Propagate correlation IDs and auth headers
        .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler()
        {
            PooledConnectionLifetime = TimeSpan.FromMinutes(5),  // DNS cache lifetime
        })
        .SetHandlerLifetime(Timeout.InfiniteTimeSpan);  // Prevent handler recycling
}
```

**Why this matters:**
- **Header Propagation**: Correlation IDs and authentication headers flow from incoming requests to outgoing API calls, enabling distributed tracing
- **DNS Cache Lifetime**: The 5-minute `PooledConnectionLifetime` prevents stale DNS entries when services are redeployed
- **Handler Lifetime**: `Timeout.InfiniteTimeSpan` prevents the default 2-minute handler recycling, which can cause socket exhaustion

**Standard .NET approach** would be to use `services.AddHttpClient()` directly ([Official Docs](https://learn.microsoft.com/aspnet/core/fundamentals/http-requests)).

### AddRetryHandling (Internal Library)

This extension from `Directorate.Health.Library.HttpExtensions` adds Polly-based retry handling:

```csharp
// From Library.HttpExtensions/HttpClientPollyExtensions.cs
public static IHttpClientBuilder AddRetryHandling(this IHttpClientBuilder builder, int retryCount = 5)
{
    // Jitter the delay to prevent thundering herd
    var delay = Backoff.DecorrelatedJitterBackoffV2(
        medianFirstRetryDelay: TimeSpan.FromSeconds(1), 
        retryCount: retryCount);

    var retryPolicy = HttpPolicyExtensions.HandleTransientHttpError()
        .OrResult(msg => msg.StatusCode == HttpStatusCode.RequestTimeout)
        .WaitAndRetryAsync(delay);

    builder
        .SetHandlerLifetime(TimeSpan.FromMinutes(5))
        .AddPolicyHandler(retryPolicy);

    return builder;
}
```

**What it handles:**
- 5xx server errors (except 501 and 505)
- 408 Request Timeout
- Network failures or DNS resolution errors

**Why jittered backoff?** When multiple clients retry simultaneously (thundering herd), they can overwhelm the recovering service. Jittered backoff randomizes retry delays to spread out the load.

**External Resource:** [Polly Documentation](https://www.pollydocs.org)

### EnsureSuccessAsync (Internal Library)

This extension from `Directorate.Health.Library.HttpExtensions` provides enhanced error handling:

```csharp
// From Library.HttpExtensions/HttpResponseMessageExtensions.cs
public static async Task<HttpResponseMessage> EnsureSuccessAsync(this HttpResponseMessage response)
{
    if (response.IsSuccessStatusCode)
        return response;

    // Parse RFC 7807 ProblemDetails on 400 errors
    if (response.StatusCode == HttpStatusCode.BadRequest)
    {
        var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        if (problemDetails != null)
        {
            throw new HttpRequestException(problemDetails.Detail, null, statusCode: response.StatusCode);
        }
    }

    // Fall back to standard behavior
    response.EnsureSuccessStatusCode();
    return response;
}
```

**Why this matters:** The `auth-service` returns RFC 7807 ProblemDetails on validation errors. This extension parses those details and includes them in the exception message, making debugging much easier.

**Standard .NET approach** would be to use `response.EnsureSuccessStatusCode()` which only includes the status code in the exception ([Official Docs](https://learn.microsoft.com/aspnet/core/web-api/handle-errors)).

## Data Transfer Objects

The layer uses DTOs from the `Directorate.Health.Authorization.Service.Contracts` NuGet package. This ensures consistency between the UI and the backend API.

Key DTOs include:

- **User** - User entity with properties like Id, NationalId, Email, FullName
- **Role** - Role entity with Id, Name, Description, Enabled
- **Application** - Application entity with Id, Name, Description
- **Institution** - Institution entity with Id, Name, Description
- **Apikey** - API key entity with Id, Value, Authority, Environment, SystemName, Enabled, Expires
- **ScopeType** - Scope type entity with Id, Name, Description, IsEnabled
- **SettingType** - Setting type entity with Id, Name, DefaultValue, IsEnabled
- **UserRole** - Junction entity linking users to roles with temporal validity

## Health Check

The `AuthorizationApiHealthCheck` verifies that the Authorization Service API is available:

```csharp
public class AuthorizationApiHealthCheck : IHealthCheck
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IMemoryCache _memoryCache;

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var client = _httpClientFactory.CreateClient(Constants.HttpClientName);
            var response = await client.GetAsync("system/alive", cancellationToken);
            
            if (response.IsSuccessStatusCode)
            {
                return HealthCheckResult.Healthy("Authorization API is available");
            }
            
            return HealthCheckResult.Unhealthy(
                $"Authorization API returned {response.StatusCode}");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy(
                "Authorization API is unavailable", ex);
        }
    }
}
```

The health check is tagged with `ReadyTag`, meaning it is included in the readiness probe but not the liveness probe.

## Error Handling

The layer handles various error scenarios:

**HTTP Errors**: The `EnsureSuccessAsync()` method throws an exception for non-success status codes, which is caught and handled by the exception middleware.

**Deserialization Errors**: If the response cannot be deserialized, a `JsonException` is thrown.

**Network Errors**: Network failures result in `HttpRequestException`, which may be retried by the retry handler.

**Resource Not Found**: When an API returns success but with null or empty data, a `ResourceNotFoundException` may be thrown to indicate the resource doesn't exist.

## API Endpoints

The layer communicates with the following Authorization Service API endpoints:

### Auth Domain Endpoints

- `GET /api/authorizations/users` - List all users
- `GET /api/authorizations/users/{id}` - Get user by ID
- `POST /api/authorizations/users` - Create user
- `PUT /api/authorizations/users/{id}` - Update user
- `DELETE /api/authorizations/users/{id}` - Delete user

Similar patterns apply for roles, applications, institutions, and token exchange configurations.

### Apikeys Domain Endpoints

- `GET /api/apikeys` - List all API keys
- `GET /api/apikeys/{id}` - Get API key by ID
- `POST /api/apikeys` - Create API key
- `PUT /api/apikeys/{id}` - Update API key
- `DELETE /api/apikeys/{id}` - Delete API key

Similar patterns apply for scopes and settings.

## Testing

API access implementations can be tested using mock HTTP handlers:

```csharp
[Fact]
public async Task GetUsersAsync_ReturnsUsers()
{
    // Arrange
    var users = new[] { new User { Id = 1, Email = "test@example.com" } };
    var handler = new MockHttpMessageHandler(JsonSerializer.Serialize(users));
    var client = new HttpClient(handler) { BaseAddress = new Uri("https://api.example.com/") };
    
    var factory = new Mock<IHttpClientFactory>();
    factory.Setup(x => x.CreateClient(Constants.HttpClientName)).Returns(client);
    
    var apiAccess = new UserApiAccess(factory.Object, Mock.Of<ILogger<UserApiAccess>>());
    
    // Act
    var result = await apiAccess.GetUsersAsync();
    
    // Assert
    result.Should().HaveCount(1);
    result.First().Email.Should().Be("test@example.com");
}
```
