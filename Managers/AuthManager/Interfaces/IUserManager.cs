using Directorate.Health.Authorization.Contracts.Authorization.Roles;
using Directorate.Health.Authorization.Contracts.Authorization.Users;

namespace Directorate.Health.AuthorizationUI.Managers.AuthManager.Interfaces;

/// <summary>
/// Provides business logic operations for managing users in the Authorization UI.
/// This interface abstracts user management operations and handles business rules
/// such as role normalization and audit trail population.
/// </summary>
/// <remarks>
/// Implementations coordinate with the Repositories layer through
/// <see cref="DataAccess.AuthorizationServiceApiAccess.Auth.Interfaces.IUserApiAccess"/>
/// and automatically populate audit fields (IssuedBy) using the current authenticated user.
/// Role assignments are normalized to handle the "all institutions" special case where
/// <see cref="UserRole.InstitutionId"/> of 0 is converted to <c>null</c> for API calls.
/// </remarks>
public interface IUserManager
{
    /// <summary>
    /// Retrieves all users from the Authorization Service.
    /// </summary>
    /// <returns>
    /// An array of all <see cref="User"/> entities in the system. Returns an empty array
    /// if no users exist.
    /// </returns>
    /// <remarks>
    /// The returned users include their associated roles. Note that role
    /// <see cref="UserRole.InstitutionId"/> values may be <c>null</c> from the API,
    /// representing "all institutions".
    /// </remarks>
    Task<User[]> GetUsersAsync();

    /// <summary>
    /// Retrieves a single user by their unique identifier.
    /// </summary>
    /// <param name="userId">The unique identifier of the user to retrieve.</param>
    /// <returns>
    /// The <see cref="User"/> entity if found, or <c>null</c> if no user exists with
    /// the specified ID.
    /// </returns>
    /// <remarks>
    /// The returned user includes their associated roles with full role and institution details.
    /// </remarks>
    Task<User?> GetUserAsync(long userId);

    /// <summary>
    /// Creates a new user in the Authorization Service.
    /// </summary>
    /// <param name="nationalId">
    /// The user's national ID (kennitala). Must be unique in the system.
    /// </param>
    /// <param name="fullName">The user's full name for display purposes.</param>
    /// <param name="email">
    /// The user's email address, or <c>null</c> if not provided.
    /// </param>
    /// <param name="enabledState">
    /// Whether the user account should be active. Set to <c>true</c> to allow
    /// the user to authenticate.
    /// </param>
    /// <param name="roles">
    /// The initial set of roles to assign to the user. Each role specifies
    /// the role ID, application ID, and optionally an institution ID.
    /// </param>
    /// <returns>
    /// The newly created <see cref="User"/> entity with its assigned ID and
    /// populated audit fields.
    /// </returns>
    /// <remarks>
    /// The IssuedBy field is automatically populated from the current authenticated user.
    /// Role assignments with <see cref="UserRole.InstitutionId"/> of 0 are converted to
    /// <c>null</c> before sending to the API, representing "all institutions".
    /// </remarks>
    Task<User?> CreateUserAsync(string nationalId, string fullName, string? email, bool enabledState, UserRole[] roles);

    /// <summary>
    /// Updates an existing user's information in the Authorization Service.
    /// </summary>
    /// <param name="user">
    /// The <see cref="User"/> entity containing updated values. The <c>Id</c> property
    /// identifies which user to update.
    /// </param>
    /// <param name="roles">
    /// The complete set of roles for the user. This replaces all existing role assignments.
    /// </param>
    /// <returns>
    /// The updated <see cref="User"/> entity with refreshed data from the server.
    /// </returns>
    /// <remarks>
    /// The IssuedBy field is automatically populated from the current authenticated user.
    /// Role assignments with <see cref="UserRole.InstitutionId"/> of 0 are converted to
    /// <c>null</c> before sending to the API, representing "all institutions".
    /// </remarks>
    Task<User?> UpdateUserAsync(User user, UserRole[] roles);

    /// <summary>
    /// Updates only the enabled state for a user, leaving all other properties unchanged.
    /// </summary>
    /// <param name="userId">The unique identifier of the user to update.</param>
    /// <param name="enabled">
    /// The new enabled state. Set to <c>false</c> to disable the user account,
    /// preventing authentication.
    /// </param>
    /// <returns>
    /// The updated <see cref="User"/> entity with refreshed data from the server.
    /// </returns>
    /// <remarks>
    /// This method is useful for quickly enabling or disabling user accounts without
    /// modifying other user properties. The IssuedBy field is automatically populated
    /// from the current authenticated user.
    /// </remarks>
    Task<User?> UpdateUserEnabledStateAsync(long userId, bool enabled);

    /// <summary>
    /// Searches for users matching the specified query string.
    /// </summary>
    /// <param name="searchQuery">
    /// The search term to match against user properties. The search is performed
    /// server-side and may match against national ID, full name, or email.
    /// </param>
    /// <returns>
    /// An array of <see cref="User"/> entities matching the search criteria,
    /// or <c>null</c> if the search fails.
    /// </returns>
    /// <remarks>
    /// The exact matching behavior is determined by the Authorization Service backend.
    /// Returns an empty array if no matches are found.
    /// </remarks>
    Task<User[]?> SearchUsersAsync(string searchQuery);

    /// <summary>
    /// Permanently deletes a user from the Authorization Service.
    /// </summary>
    /// <param name="userId">The unique identifier of the user to delete.</param>
    /// <returns>
    /// <c>true</c> if the user was successfully deleted; <c>false</c> if the user was not found.
    /// </returns>
    Task<bool> DeleteUserAsync(long userId);
}
