using Directorate.Health.Authorization.Contracts.Authorization.Institutions;
using Directorate.Health.Authorization.Contracts.Authorization.Roles;
using Directorate.Health.Authorization.Contracts.Authorization.Users;
using Directorate.Health.AuthorizationUI.Core.Providers.Interfaces.Providers;
using Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Auth.Interfaces;
using Directorate.Health.AuthorizationUI.Managers.AuthManager.Interfaces;

namespace Directorate.Health.AuthorizationUI.Managers.AuthManager;

/// <inheritdoc />
public class UserManager(
    IUserApiAccess userApiAccess,
    IAuthenticatedUserProvider authenticatedUserProvider)
    : IUserManager
{
    /// <inheritdoc />
    public async Task<User[]> GetUsersAsync()
    {
        var users = await userApiAccess.GetUsersAsync();

        // Update user institutions if necessary to account for the special "all" value
        foreach (var user in users)
        {
            user.Roles = ProcessUserRolesBeforeDisplay(user.Roles);
        }

        return users.ToArray();
    }

    /// <inheritdoc />
    public async Task<User[]?> SearchUsersAsync(string searchQuery)
    {
        var users = await userApiAccess.SearchUsersAsync(searchQuery);

        // Update user institutions if necessary to account for the special "all" value
        foreach (var user in users)
        {
            user.Roles = ProcessUserRolesBeforeDisplay(user.Roles);
        }

        return users.ToArray();
    }

    /// <inheritdoc />
    public async Task<User?> GetUserAsync(long userId)
    {
        if (userId <= 0)
        {
            return null;
        }

        var user = await userApiAccess.GetUserAsync(userId);
        if (user != null)
        {
            // Update user institutions if necessary to account for the special "all" value
            user.Roles = ProcessUserRolesBeforeDisplay(user.Roles);
        }

        return user;
    }

    /// <inheritdoc />
    public async Task<User?> CreateUserAsync(string nationalId, string fullName, string? email, bool enabledState, UserRole[] roles)
    {
        var rolesDedup = ProcessUserRolesBeforeSave(roles);
        return await userApiAccess.CreateUserAsync(NormalizeNationalId(nationalId)!,
                                                   fullName,
                                                   email,
                                                   enabledState,
                                                   authenticatedUserProvider.UserName,
                                                   rolesDedup ?? []);
    }

    /// <inheritdoc />
    public async Task<User?> UpdateUserAsync(User user, UserRole[]? roles)
    {
        if (user.Id <= 0)
        {
            return null;
        }

        var rolesDedup = ProcessUserRolesBeforeSave(roles);
        return await userApiAccess.UpdateUserAsync(user.Id,
                                                   NormalizeNationalId(user.NationalId),
                                                   user.FullName,
                                                   user.Email,
                                                   user.Enabled,
                                                   authenticatedUserProvider.UserName,
                                                   rolesDedup);
    }

    /// <inheritdoc />
    public async Task<User?> UpdateUserEnabledStateAsync(long userId, bool enabled)
    {
        return await UpdateUserAsync(new User { Id = userId, Enabled = enabled }, null);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteUserAsync(long userId)
    {
        if (userId <= 0)
        {
            return false;
        }

        return await userApiAccess.DeleteUserAsync(userId);
    }

    /// <summary>
    /// Strips formatting characters (e.g. the dash in 010130-2989) so the national id is sent as 10 digits
    /// </summary>
    /// <param name="nationalId"></param>
    /// <returns></returns>
    private static string? NormalizeNationalId(string? nationalId)
    {
        return nationalId == null ? null : new string(nationalId.Where(char.IsDigit).ToArray());
    }

    /// <summary>
    /// Deduplicates roles and fixes special institution entry UI case
    /// </summary>
    /// <param name="roles"></param>
    /// <returns></returns>
    private static UserRole[]? ProcessUserRolesBeforeSave(UserRole[]? roles)
    {
        // Handle the special institution entry
        foreach (var role in roles?.Where(e => e.InstitutionId is <= 0) ?? [])
        {
            // Override the special entry with null value, this will make the entry apply to all values
            role.InstitutionId = null;
        }

        return roles?.ToArray();
    }

    /// <summary>
    /// Assigns special institution entries to correct UI values before binding to UI elements
    /// </summary>
    /// <param name="roles"></param>
    /// <returns></returns>
    private static UserRole[]? ProcessUserRolesBeforeDisplay(UserRole[]? roles)
    {
        foreach (var role in roles?.Where(e => e.InstitutionId == null) ?? [])
        {
            role.InstitutionId = 0;
            role.InstitutionName = "*";
        }

        return roles;
    }
}
