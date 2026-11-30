# Backend Integration

This document details the integration between the Authorization UI Web application and the auth-service backend, including API endpoints, data contracts, and communication patterns.

## Overview

The Authorization UI Web application acts as a client interface to the Authorization Service API (auth-service). All data operations are performed through HTTP API calls to the backend service. The UI does not have direct database access; instead, it relies entirely on the backend API for data persistence and business logic execution.

## Architecture Relationship

```
┌─────────────────────────────────────────┐
│     Authorization UI Web                │
│     (This Application)                  │
│                                         │
│  ┌─────────────────────────────────┐   │
│  │  AuthorizationServiceApiAccess  │   │
│  │  (HTTP Client Layer)            │   │
│  └──────────────┬──────────────────┘   │
└─────────────────┼───────────────────────┘
                  │ HTTP/HTTPS
                  │
┌─────────────────▼───────────────────────┐
│     Authorization Service (auth-service)│
│     (Backend API)                       │
│                                         │
│  ┌─────────────────────────────────┐   │
│  │  FastEndpoints API Layer        │   │
│  └──────────────┬──────────────────┘   │
│                 │                       │
│  ┌──────────────▼──────────────────┐   │
│  │  Manager Layer                  │   │
│  └──────────────┬──────────────────┘   │
│                 │                       │
│  ┌──────────────▼──────────────────┐   │
│  │  Database Access Layer          │   │
│  └──────────────┬──────────────────┘   │
└─────────────────┼───────────────────────┘
                  │
    ┌─────────────┴─────────────┐
    │                           │
┌───▼───────────┐   ┌───────────▼───┐
│ Auth_Entries  │   │ Auth_Apikeys  │
│ (SQL Server)  │   │ (SQL Server)  │
└───────────────┘   └───────────────┘
```

## Backend Service Overview

The auth-service is a centralized authentication and authorization gateway that provides:

**JWT Token Management**: Issues and validates JSON Web Tokens for user authentication with role-based access control scoped to applications and institutions.

**API Key Administration**: Manages service-to-service authentication with configurable scopes and settings.

**User and Role Management**: Maintains user-role-application-institution relationships with temporal validity.

**Token Exchange**: Enables token exchange with external identity providers like Island.is.

## API Endpoints

### Authorization Domain Endpoints

The UI communicates with the following auth-service endpoints for authorization management:

#### Users

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/authorizations/users` | List all users |
| GET | `/api/authorizations/users/{id}` | Get user by ID |
| GET | `/api/authorizations/users/search?term={term}` | Search users |
| POST | `/api/authorizations/users` | Create a new user |
| PUT | `/api/authorizations/users/{id}` | Update an existing user |
| DELETE | `/api/authorizations/users/{id}` | Delete a user |

#### Roles

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/authorizations/roles` | List all roles |
| GET | `/api/authorizations/roles/{id}` | Get role by ID |
| POST | `/api/authorizations/roles` | Create a new role |
| PUT | `/api/authorizations/roles/{id}` | Update an existing role |
| DELETE | `/api/authorizations/roles/{id}` | Delete a role |

#### Applications

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/authorizations/applications` | List all applications |
| GET | `/api/authorizations/applications/{id}` | Get application by ID |
| POST | `/api/authorizations/applications` | Create a new application |
| PUT | `/api/authorizations/applications/{id}` | Update an existing application |
| DELETE | `/api/authorizations/applications/{id}` | Delete an application |

#### Institutions

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/authorizations/institutions` | List all institutions |
| GET | `/api/authorizations/institutions/{id}` | Get institution by ID |
| POST | `/api/authorizations/institutions` | Create a new institution |
| PUT | `/api/authorizations/institutions/{id}` | Update an existing institution |
| DELETE | `/api/authorizations/institutions/{id}` | Delete an institution |

#### Token Exchange Configuration

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/authorizations/tokenexchange` | List all token exchange configs |
| GET | `/api/authorizations/tokenexchange/{id}` | Get config by ID |
| POST | `/api/authorizations/tokenexchange` | Create a new config |
| PUT | `/api/authorizations/tokenexchange/{id}` | Update an existing config |
| DELETE | `/api/authorizations/tokenexchange/{id}` | Delete a config |

### API Key Domain Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/apikeys` | List all API keys |
| GET | `/api/apikeys/{id}` | Get API key by ID |
| GET | `/api/apikeys/search?term={term}` | Search API keys |
| POST | `/api/apikeys` | Create a new API key |
| PUT | `/api/apikeys/{id}` | Update an existing API key |
| DELETE | `/api/apikeys/{id}` | Delete an API key |

#### Scopes

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/apikeys/scopes` | List all scope types |
| GET | `/api/apikeys/{id}/scopes` | Get scopes for an API key |
| PUT | `/api/apikeys/{id}/scopes` | Update scopes for an API key |

#### Settings

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/apikeys/settings` | List all setting types |
| GET | `/api/apikeys/{id}/settings` | Get settings for an API key |
| PUT | `/api/apikeys/{id}/settings` | Update settings for an API key |

### Health and Monitoring Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/system/alive` | Liveness probe |
| GET | `/system/ready` | Readiness probe |
| GET | `/system/metrics` | Prometheus metrics |

## Data Contracts

The UI and backend share data contracts through the `Directorate.Health.Authorization.Service.Contracts` NuGet package. This ensures type safety and consistency between the two applications.

### User Contract

```csharp
public class User
{
    public int Id { get; set; }
    public string NationalId { get; set; }
    public string Email { get; set; }
    public string FullName { get; set; }
    public bool Enabled { get; set; }
    public IEnumerable<UserRole> Roles { get; set; }
    public DateTime Created { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? Updated { get; set; }
    public string? UpdatedBy { get; set; }
}
```

### UserRole Contract

```csharp
public class UserRole
{
    public int UserId { get; set; }
    public int RoleId { get; set; }
    public int ApplicationId { get; set; }
    public int? InstitutionId { get; set; }
    public bool Enabled { get; set; }
    public DateTime ValidFrom { get; set; }
    public DateTime ValidTo { get; set; }
}
```

### Role Contract

```csharp
public class Role
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public bool Enabled { get; set; }
}
```

### Application Contract

```csharp
public class Application
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public bool Enabled { get; set; }
}
```

### Institution Contract

```csharp
public class Institution
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public bool Enabled { get; set; }
}
```

### Apikey Contract

```csharp
public class Apikey
{
    public int Id { get; set; }
    public string Value { get; set; }
    public string Authority { get; set; }
    public string Environment { get; set; }
    public string SystemName { get; set; }
    public bool Enabled { get; set; }
    public DateTime? Expires { get; set; }
    public IEnumerable<ApikeyScope> Scopes { get; set; }
    public IEnumerable<ApikeySetting> Settings { get; set; }
}
```

### ScopeType Contract

```csharp
public class ScopeType
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public bool IsEnabled { get; set; }
}
```

### SettingType Contract

```csharp
public class SettingType
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string DefaultValue { get; set; }
    public bool IsEnabled { get; set; }
}
```

### TokenExchangeConfig Contract

```csharp
public class TokenExchangeConfig
{
    public int Id { get; set; }
    public string JwksUrl { get; set; }
    public string JwtIssuer { get; set; }
    public string JwtNationalIdClaimName { get; set; }
    public IEnumerable<string> ApplicationIds { get; set; }
    public bool Enabled { get; set; }
}
```

## HTTP Client Configuration

The UI configures an HTTP client to communicate with the backend:

```csharp
services.AddHttpClientWithPropagation(
    Constants.HttpClientName,
    (provider, client) =>
    {
        var config = provider.GetService<IOptions<AuthorizationServiceConfiguration>>()?.Value;
        
        client.BaseAddress = new Uri(config.BaseAddress);
        client.Timeout = TimeSpan.FromSeconds(config.TimeoutSec);
        
        if (!string.IsNullOrWhiteSpace(config.Authorization))
        {
            client.DefaultRequestHeaders.Add("Authorization", config.Authorization);
        }
    })
    .AddRetryHandling();
```

### Request Propagation

The `AddHttpClientWithPropagation` method ensures that certain headers from incoming requests are propagated to outgoing API calls:

- **X-Correlation-Id**: For distributed tracing
- **X-Request-Id**: For request tracking
- **Authorization**: User authentication token (if applicable)

### Retry Handling

The `AddRetryHandling()` method adds automatic retry logic for transient failures:

- Retries on HTTP 5xx errors
- Retries on network timeouts
- Exponential backoff between retries
- Maximum retry count (typically 3)

## Authentication Flow

### User Authentication

The UI authenticates users via Island.is OpenID Connect. Once authenticated, the user's identity is maintained in a session cookie. The UI does not directly authenticate with the backend API for user operations.

### Backend API Authentication

The UI authenticates with the backend API using an API key configured in `appsettings.json`:

```json
{
  "AuthorizationService": {
    "BaseAddress": "https://auth-service.example.com/",
    "Authorization": "ApiKey your-api-key-here"
  }
}
```

This API key must have the appropriate scopes to perform the operations required by the UI.

## Error Handling

### HTTP Error Responses

The backend returns RFC 7807 Problem Details for errors:

```json
{
  "type": "https://tools.ietf.org/html/rfc7807",
  "title": "Validation Error",
  "status": 400,
  "detail": "One or more validation errors occurred.",
  "instance": "/api/authorizations/users",
  "traceId": "00-abc123-def456-00",
  "errors": {
    "Email": ["Email is required", "Email format is invalid"]
  }
}
```

### UI Error Handling

The UI handles backend errors in the API access layer:

```csharp
public async Task<User> CreateUserAsync(User user)
{
    var client = _httpClientFactory.CreateClient(Constants.HttpClientName);
    var response = await client.PostAsJsonAsync("api/authorizations/users", user);
    
    // EnsureSuccessAsync throws on non-success status codes
    await response.EnsureSuccessAsync();
    
    return await response.Content.ReadFromJsonAsync<User>();
}
```

The `EnsureSuccessAsync` method:
1. Checks the response status code
2. For non-success codes, reads the Problem Details response
3. Throws an appropriate exception with error details

### Exception Types

- **HttpRequestException**: Network or connection errors
- **ValidationException**: Validation errors from the backend
- **ResourceNotFoundException**: Entity not found (404)
- **UnauthorizedException**: Authentication failures (401)
- **ForbiddenException**: Authorization failures (403)

## Data Synchronization

### Read Operations

The UI fetches data from the backend on each page load. There is no client-side caching of entity data to ensure users always see the latest information.

### Write Operations

Write operations (create, update, delete) are immediately sent to the backend. The UI waits for the backend response before updating the display.

### Optimistic vs Pessimistic Updates

The UI uses pessimistic updates:
1. User submits a change
2. UI sends request to backend
3. UI waits for backend response
4. On success, UI updates the display
5. On failure, UI shows error message

This approach ensures data consistency but may feel slower than optimistic updates.

## Backend Database Schema

The backend uses two SQL Server databases:

### Auth_Entries Database

Stores user authorization data:

- **User**: User accounts with NationalId, Email, FullName
- **Role**: Role definitions with Name, Description
- **Application**: Application definitions
- **Institution**: Institution definitions
- **UserRole**: Junction table linking users to roles with temporal validity
- **UserClaim**: Additional claims for users

### Auth_Apikeys Database

Stores API key data:

- **Apikey**: API key records with Value, Authority, Environment, SystemName
- **ScopeType**: Available scope definitions
- **SettingType**: Available setting definitions
- **ApikeyScope**: Junction table linking API keys to scopes
- **ApikeySetting**: Junction table linking API keys to settings with values

## Key Integration Points

### User Management

When creating or updating a user, the UI:
1. Collects user data and role assignments from the form
2. Validates input using FluentValidation
3. Sends the user object to the backend
4. The backend validates and persists the data
5. The backend returns the created/updated user
6. The UI displays the result

### API Key Management

When creating an API key, the UI:
1. Collects Authority, Environment, and SystemName
2. Sends the creation request to the backend
3. The backend generates a unique API key value
4. The backend creates the API key record
5. The backend returns the complete API key (including the generated value)
6. The UI displays the new API key (value shown only once)

### Role Assignment

User-role assignments include:
- **RoleId**: The role being assigned
- **ApplicationId**: The application scope
- **InstitutionId**: Optional institution scope
- **ValidFrom/ValidTo**: Temporal validity period

The backend enforces that:
- The role, application, and institution must exist
- ValidFrom must be before ValidTo
- Overlapping assignments are handled appropriately

## Health Check Integration

The UI includes a health check that verifies backend connectivity:

```csharp
public class AuthorizationApiHealthCheck : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken)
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
}
```

This health check is included in the UI's readiness probe, ensuring the UI is only marked as ready when it can communicate with the backend.

## Versioning and Compatibility

### Contract Versioning

The `Directorate.Health.Authorization.Service.Contracts` NuGet package is versioned. Both the UI and backend must use compatible versions.

Current version: Check the project file for the exact version.

### API Versioning

The backend API does not currently use explicit versioning in the URL. Breaking changes are coordinated between the UI and backend deployments.

### Deployment Coordination

When deploying changes that affect the API contract:
1. Deploy the backend with backward-compatible changes
2. Deploy the UI with the new contract version
3. Remove backward compatibility from the backend (if needed)

## Troubleshooting Integration Issues

### Connection Failures

1. Verify the `AuthorizationService.BaseAddress` configuration
2. Check network connectivity between UI and backend
3. Verify firewall rules allow the connection
4. Check the backend health endpoint directly

### Authentication Failures

1. Verify the API key is correct
2. Check the API key has the required scopes
3. Verify the API key is not expired or disabled

### Data Inconsistencies

1. Check for validation errors in the backend logs
2. Verify the contract versions match
3. Check for concurrent modification issues

### Performance Issues

1. Check backend response times
2. Review timeout configuration
3. Check for N+1 query patterns in the UI
4. Review backend database performance
