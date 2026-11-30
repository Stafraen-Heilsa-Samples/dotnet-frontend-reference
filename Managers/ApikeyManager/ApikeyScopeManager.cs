using Directorate.Health.Authorization.Contracts.Apikeys;
using Directorate.Health.AuthorizationUI.Core.Providers.Interfaces.Providers;
using Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Apikeys.Interfaces;
using Directorate.Health.AuthorizationUI.Managers.ApikeyManager.Interfaces;
using Microsoft.Extensions.Logging;

namespace Directorate.Health.AuthorizationUI.Managers.ApikeyManager;

/// <inheritdoc />
public class ApikeyScopeManager(
    IApikeyScopeApiAccess apikeyScopeApiAccess,
    IAuthenticatedUserProvider authenticatedUserProvider)
    : IApikeyScopeManager
{
    /// <inheritdoc />
    public async Task<ScopeType[]> GetScopesAsync()
    {
        return await apikeyScopeApiAccess.GetScopesAsync();
    }

    /// <inheritdoc />
    public async Task<ScopeType?> GetScopeAsync(long scopeId)
    {
        return await apikeyScopeApiAccess.GetScopeAsync(scopeId);
    }

    /// <inheritdoc />
    public async Task<ScopeType[]?> UpsertScopesAsync(ScopeType[] editScopes, ScopeType[] newScopes)
    {
        // Iterate all scopes that were sent in and perform an update or create for them
        // Check if their name collide
        var uniqueNewScopes = newScopes.Where(x => !editScopes.Any(a => a.Name!.Equals(x.Name, StringComparison.OrdinalIgnoreCase)))
                                       .ToArray();

        // Write the scope changes
        await apikeyScopeApiAccess.UpsertScopesAsync(uniqueNewScopes, editScopes, authenticatedUserProvider.UserName);

        // Get all the scopes from the database again
        return await apikeyScopeApiAccess.GetScopesAsync();
    }
}
