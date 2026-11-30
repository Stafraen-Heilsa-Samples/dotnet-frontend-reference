using Directorate.Health.AuthorizationUI.Core.Providers.Interfaces.Providers;
using Microsoft.AspNetCore.Http;

namespace Directorate.Health.AuthorizationUI.Core.Providers.Providers;

/// <inheritdoc />
public class AuthenticatedUserProvider(IHttpContextAccessor httpContextAccessor)
    : IAuthenticatedUserProvider
{
    /// <inheritdoc />
    public string? UserName => httpContextAccessor.HttpContext?.User?.Claims?.FirstOrDefault(x => x.Type == "nationalId")?.Value;

    /// <inheritdoc />
    public string? FullName => httpContextAccessor.HttpContext?.User?.Claims?.FirstOrDefault(x => x.Type == "name")?.Value;
}
