using Directorate.Health.Authorization.Contracts.Authorization.Roles;
using Directorate.Health.AuthorizationUI.Core.Providers.Interfaces.Providers;
using Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Auth.Interfaces;
using Directorate.Health.AuthorizationUI.Managers.AuthManager.Interfaces;

namespace Directorate.Health.AuthorizationUI.Managers.AuthManager;

/// <inheritdoc />
public class RoleManager(
    IRoleApiAccess roleApiAccess,
    IAuthenticatedUserProvider authenticatedUserProvider)
    : IRoleManager
{
    /// <inheritdoc />
    public async Task<Role[]> GetRolesAsync()
    {
        return await roleApiAccess.GetRolesAsync();
    }

    /// <inheritdoc />
    public async Task<Role?> GetRoleAsync(long roleId)
    {
        return await roleApiAccess.GetRoleAsync(roleId);
    }

    /// <inheritdoc />
    public async Task<Role[]?> UpsertRolesAsync(Role[] newRoles, Role[] updateRoles)
    {
        // Iterate all items that were sent in and perform an update or create for them
        // Check if their name collide
        var uniqueNewRoles = newRoles.Where(x => !updateRoles.Any(a => a.Name!.Equals(x.Name, StringComparison.OrdinalIgnoreCase)))
                                      .ToArray();

        // Update existing
        await roleApiAccess.UpsertRolesAsync(uniqueNewRoles, updateRoles, authenticatedUserProvider.UserName);

        // Get all the scopes from the database again
        return await GetRolesAsync();
    }
}
