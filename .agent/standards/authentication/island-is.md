# Authentication

Island.is as primary identity provider. Two setup patterns depending on whether SAGA token support is needed.

## Full Multi-Auth Setup (with SAGA)
When the application needs to support multiple authentication mechanisms (Island.is, SAGA tokens, cookies):
```csharp
builder.Services
       .AddMultiAuthentication()
       .AddIslandIsAuthenticationWithTokenExchange(builder.Configuration, ApplicationName)
       .AddSagaTokenAuthentication(builder.Configuration, ApplicationName, sagaTokenExchangeName)
       .AddCookieAuthentication(builder.Configuration);
```
`AddMultiAuthentication()` from `Directorate.Health.Library.CoreAuthentication` auto-detects auth scheme:
- Cookie present -> Cookie authentication
- `Authorization: apikey ...` -> API key authentication
- SAGA cookie or `Authorization: saga ...` -> SAGA authentication
- Default -> OpenID Connect (Island.is)

Reference: Stafraen-Heilsa/medicaldevices-ui-web `Clients/MedicalDevicesWebClient/Program.cs`

## Simple Setup (Island.is only)
When only Island.is OIDC and cookie auth are needed:
```csharp
builder.Services
       .AddIslandIsAuthenticationWithTokenExchange(builder.Configuration, ApplicationName)
       .AddCookieAuthentication(builder.Configuration);
```
Reference: Stafraen-Heilsa/authorization-ui-web `Clients/AuthorizationWebClient/Program.cs`

## Authorization Policy
All pages authenticated by default:
```csharp
builder.Services
       .AddAuthorizationBuilder()
       .SetFallbackPolicy(new AuthorizationPolicyBuilder()
                          .RequireAuthenticatedUser()
                          .RequireClaim($"Authorized.{ApplicationName}")
                          .Build());
```

## Cookie Security
```csharp
builder.Services.Configure<CookiePolicyOptions>(options =>
{
    options.Secure = CookieSecurePolicy.Always;
});
```

## Rules
- All pages authenticated by default via fallback policy
- Use `[AllowAnonymous]` only for genuinely public pages
- Token exchange with EL authorization service
- Cookies always secure
- Choose simple or multi-auth setup based on whether SAGA token support is required
