using System.Collections;
using Directorate.Health.Authorization.Contracts.Authorization.Roles;

namespace Directorate.Health.AuthorizationUI.Managers.AuthManager.Interfaces;

/// <summary>
/// Provides business logic operations for managing roles in the Authorization UI.
/// Roles define the types of permissions that can be assigned to users within the system.
/// </summary>
/// <remarks>
/// Implementations coordinate with the Repositories layer through
/// <see cref="DataAccess.AuthorizationServiceApiAccess.Auth.Interfaces.IRoleApiAccess"/>
/// and automatically populate audit fields (IssuedBy) using the current authenticated user.
/// Roles are used in combination with applications and institutions to define user permissions.
/// </remarks>
public interface IRoleManager
{
    /// <summary>
    /// Retrieves all roles from the Authorization Service.
    /// </summary>
    /// <returns>
    /// An array of all <see cref="Role"/> entities in the system. Returns an empty array
    /// if no roles exist.
    /// </returns>
    /// <remarks>
    /// The returned roles are used to populate dropdown selections when assigning
    /// roles to users in the UI.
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
    /// <returns>
    /// The complete array of roles after the operation, or <c>null</c> if the operation fails.
    /// </returns>
    /// <remarks>
    /// The IssuedBy field is automatically populated from the current authenticated user.
    /// After the upsert operation, the method retrieves and returns the current state of all roles.
    /// </remarks>
    Task<Role[]?> UpsertRolesAsync(Role[] newRoles, Role[] updateRoles);
}
