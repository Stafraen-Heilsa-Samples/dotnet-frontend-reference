using System.Collections;
using Directorate.Health.Authorization.Contracts.Authorization.Roles;
using Directorate.Health.Authorization.Contracts.Authorization.Users;

namespace Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Auth.Interfaces;

/// <summary>
/// Provides low-level HTTP API access to user-related endpoints in the Authorization Service.
/// This interface defines the contract for communicating with the backend service for all
/// user CRUD operations.
/// </summary>
/// <remarks>
/// Implementations make HTTP calls to the Authorization Service API endpoints under
/// <c>api/authorizations/user*</c>. This interface is consumed by the Manager layer
/// (<code>Managers.AuthManager.Interfaces.IUserManager</code>) which adds business logic
/// such as role normalization for the "all institutions" special case.
/// </remarks>
public interface IUserApiAccess
{
    /// <summary>
    /// Retrieves all users from the Authorization Service.
    /// </summary>
    /// <returns>
    /// An array of all <see cref="User"/> entities in the system. Returns an empty array
    /// if no users exist.
    /// </returns>
    /// <remarks>
    /// Calls <c>GET api/authorizations/users</c>. The returned users include their
    /// associated roles. Note that role <see cref="UserRole.InstitutionId"/> values of
    /// <c>null</c> from the API represent "all institutions" and may need normalization
    /// for UI binding.
    /// </remarks>
    Task<User[]> GetUsersAsync();

    /// <summary>
    /// Searches for users matching the specified query string.
    /// </summary>
    /// <param name="searchQuery">
    /// The search term to match against user properties. The search is performed
    /// server-side and may match against national ID, full name, or email.
    /// </param>
    /// <returns>
    /// An array of <see cref="User"/> entities matching the search criteria.
    /// Returns an empty array if no matches are found.
    /// </returns>
    /// <remarks>
    /// Calls <c>POST api/authorizations/users/search</c> with the query in the request body.
    /// The exact matching behavior is determined by the Authorization Service backend.
    /// </remarks>
    Task<User[]> SearchUsersAsync(string searchQuery);

    /// <summary>
    /// Retrieves a single user by their unique identifier.
    /// </summary>
    /// <param name="userId">The unique identifier of the user to retrieve.</param>
    /// <returns>
    /// The <see cref="User"/> entity if found, or <c>null</c> if no user exists with
    /// the specified ID.
    /// </returns>
    /// <remarks>
    /// Calls <c>GET api/authorizations/user/{userId}</c>. The returned user includes
    /// their associated roles with full role and institution details.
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
    /// <param name="enabled">
    /// Whether the user account should be active. Set to <c>true</c> to allow
    /// the user to authenticate.
    /// </param>
    /// <param name="issuedBy">
    /// The identifier of the user creating this record, typically the current
    /// user's national ID for audit purposes.
    /// </param>
    /// <param name="roles">
    /// The initial set of roles to assign to the user. Each role specifies
    /// the role ID, application ID, and optionally an institution ID.
    /// </param>
    /// <returns>
    /// The newly created <see cref="User"/> entity with its assigned ID and
    /// populated audit fields.
    /// </returns>
    /// <exception cref="Core.Configuration.Exceptions.ResourceNotFoundException">
    /// Thrown if the API does not return the created user, indicating a system error.
    /// </exception>
    /// <remarks>
    /// Calls <c>POST api/authorizations/user/create</c>. Role assignments with
    /// <c>null</c> <see cref="UserRole.InstitutionId"/> apply to all institutions.
    /// </remarks>
    Task<User?> CreateUserAsync(string nationalId, string fullName, string? email, bool enabled, string? issuedBy, UserRole[] roles);

    /// <summary>
    /// Updates an existing user's information in the Authorization Service.
    /// </summary>
    /// <param name="userId">The unique identifier of the user to update.</param>
    /// <param name="nationalId">
    /// The new national ID, or <c>null</c> to leave unchanged.
    /// </param>
    /// <param name="fullName">
    /// The new full name, or <c>null</c> to leave unchanged.
    /// </param>
    /// <param name="email">
    /// The new email address, or <c>null</c> to leave unchanged.
    /// </param>
    /// <param name="enabled">
    /// The new enabled state, or <c>null</c> to leave unchanged.
    /// </param>
    /// <param name="issuedBy">
    /// The identifier of the user making this update, typically the current
    /// user's national ID for audit purposes.
    /// </param>
    /// <param name="roles">
    /// The complete set of roles for the user, or <c>null</c> to leave roles unchanged.
    /// When provided, this replaces all existing role assignments.
    /// </param>
    /// <returns>
    /// The updated <see cref="User"/> entity with refreshed data from the server.
    /// </returns>
    /// <exception cref="Core.Configuration.Exceptions.ResourceNotFoundException">
    /// Thrown if the API does not return the updated user, indicating the user
    /// was not found or a system error occurred.
    /// </exception>
    /// <remarks>
    /// Calls <c>POST api/authorizations/user/update</c>. Only non-null parameters
    /// are included in the update request. Role updates are all-or-nothing; passing
    /// a roles array replaces all existing assignments.
    /// </remarks>
    Task<User?> UpdateUserAsync(long userId, string? nationalId, string? fullName, string? email, bool? enabled, string? issuedBy, UserRole[]? roles);

    /// <summary>
    /// Permanently deletes a user from the Authorization Service.
    /// </summary>
    /// <param name="userId">The unique identifier of the user to delete.</param>
    /// <returns>
    /// <c>true</c> if the user was successfully deleted; <c>false</c> if the user was not found.
    /// </returns>
    /// <remarks>
    /// Calls <c>DELETE api/authorizations/user/{userId}</c>. This action permanently removes
    /// the user and all associated role assignments. This action cannot be undone.
    /// </remarks>
    Task<bool> DeleteUserAsync(long userId);
}
