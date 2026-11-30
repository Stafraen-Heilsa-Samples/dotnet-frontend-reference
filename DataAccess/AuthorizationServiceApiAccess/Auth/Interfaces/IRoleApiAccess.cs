using Directorate.Health.Authorization.Contracts.Authorization.Roles;

namespace Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Auth.Interfaces;

/// <summary>
/// Provides low-level HTTP API access to role-related endpoints in the Authorization Service.
/// Roles define the types of permissions that can be assigned to users within the system.
/// </summary>
/// <remarks>
/// Implementations make HTTP calls to the Authorization Service API endpoints under
/// <c>api/authorizations/role*</c>. Roles are used in combination with applications and
/// institutions to define user permissions through <see cref="IUserApiAccess"/>.
/// </remarks>
public interface IRoleApiAccess
{
    /// <summary>
    /// Retrieves all roles from the Authorization Service.
    /// </summary>
    /// <returns>
    /// An array of all <see cref="Role"/> entities in the system. Returns an empty array
    /// if no roles exist.
    /// </returns>
    /// <remarks>
    /// Calls <c>GET api/authorizations/roles</c>. The returned roles are used to populate
    /// dropdown selections when assigning roles to users.
    /// </remarks>
    Task<Role[]> GetRolesAsync();

    /// <summary>
    /// Retrieves a single role by its unique identifier.
    /// </summary>
    /// <param name="roleId">The unique identifier of the role to retrieve.</param>
    /// <returns>
    /// The <see cref="Role"/> entity if found, or <c>null</c> if no role exists with
    /// the specified ID.
    /// </returns>
    /// <remarks>
    /// Calls <c>GET api/authorizations/role/{roleId}</c>.
    /// </remarks>
    Task<Role?> GetRoleAsync(long roleId);

    /// <summary>
    /// Creates new roles and updates existing roles in a single operation.
    /// </summary>
    /// <param name="newRoles">
    /// Array of new <see cref="Role"/> entities to create. These should have no ID
    /// or an ID of 0.
    /// </param>
    /// <param name="updateRoles">
    /// Array of existing <see cref="Role"/> entities to update. These must have valid IDs.
    /// </param>
    /// <param name="issuedBy">
    /// The identifier of the user performing this operation, typically the current
    /// user's national ID for audit purposes.
    /// </param>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// <remarks>
    /// Calls <c>POST api/authorizations/role/upsert</c>. If both arrays are empty,
    /// no API call is made. This method does not return the created/updated roles;
    /// call <see cref="GetRolesAsync"/> afterward to retrieve the current state.
    /// </remarks>
    Task UpsertRolesAsync(Role[] newRoles, Role[] updateRoles, string? issuedBy);
}
