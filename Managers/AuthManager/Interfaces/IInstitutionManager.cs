using System.Collections;
using Directorate.Health.Authorization.Contracts.Authorization.Institutions;

namespace Directorate.Health.AuthorizationUI.Managers.AuthManager.Interfaces;

/// <summary>
/// Provides business logic operations for managing institutions in the Authorization UI.
/// Institutions represent organizations or facilities that can be associated with user role assignments.
/// </summary>
/// <remarks>
/// Implementations coordinate with the Repositories layer through
/// <see cref="DataAccess.AuthorizationServiceApiAccess.Auth.Interfaces.IInstitutionApiAccess"/>
/// and automatically populate audit fields (IssuedBy) using the current authenticated user.
/// Institutions are used in combination with roles and applications to define user permissions.
/// A special "all institutions" concept exists where an institution ID of 0 (or <c>null</c> in the API)
/// means the role applies across all institutions.
/// </remarks>
public interface IInstitutionManager
{
    /// <summary>
    /// Retrieves all institutions from the Authorization Service.
    /// </summary>
    /// <returns>
    /// An array of all <see cref="Institution"/> entities in the system. Returns an empty array
    /// if no institutions exist.
    /// </returns>
    /// <remarks>
    /// This method does not include the special "all institutions" entry. Use
    /// <see cref="GetInstitutionsWithAllEntryAsync"/> if you need that entry for UI dropdown binding.
    /// </remarks>
    Task<Institution[]> GetInstitutionsAsync();

    /// <summary>
    /// Retrieves a single institution by its unique identifier.
    /// </summary>
    /// <param name="institutionId">The unique identifier of the institution to retrieve.</param>
    /// <returns>
    /// The <see cref="Institution"/> entity if found, or <c>null</c> if no institution exists
    /// with the specified ID.
    /// </returns>
    Task<Institution?> GetInstitutionAsync(long institutionId);

    /// <summary>
    /// Retrieves all institutions including a special "all institutions" entry at the beginning.
    /// </summary>
    /// <returns>
    /// An array of <see cref="Institution"/> entities with a special first entry having
    /// <c>Id = 0</c> and a localized name representing "all institutions", followed by
    /// all actual institutions in the system.
    /// </returns>
    /// <remarks>
    /// This method is specifically designed for UI dropdown binding where users need to
    /// select either a specific institution or "all institutions" for a role assignment.
    /// The special entry with <c>Id = 0</c> corresponds to <c>null</c> institution ID
    /// in the API, which grants the role across all institutions.
    /// </remarks>
    Task<Institution[]> GetInstitutionsWithAllEntryAsync();

    /// <summary>
    /// Creates new institutions and updates existing institutions in a single operation.
    /// </summary>
    /// <param name="newInstitutions">
    /// Array of new <see cref="Institution"/> entities to create. These should have no ID
    /// or an ID of 0.
    /// </param>
    /// <param name="updateInstitutions">
    /// Array of existing <see cref="Institution"/> entities to update. These must have valid IDs.
    /// </param>
    /// <returns>
    /// The complete array of institutions after the operation, or <c>null</c> if the operation fails.
    /// </returns>
    /// <remarks>
    /// The IssuedBy field is automatically populated from the current authenticated user.
    /// After the upsert operation, the method retrieves and returns the current state of all institutions.
    /// </remarks>
    Task<Institution[]?> UpsertInstitutionsAsync(Institution[] newInstitutions, Institution[] updateInstitutions);
}
