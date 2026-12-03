using Directorate.Health.Authorization.Contracts.Authorization.Institutions;

namespace Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Auth.Interfaces;

/// <summary>
/// Provides low-level HTTP API access to institution-related endpoints in the Authorization Service.
/// Institutions represent organizations or facilities that can be associated with user role assignments.
/// </summary>
/// <remarks>
/// Implementations make HTTP calls to the Authorization Service API endpoints under
/// <c>api/authorizations/institution*</c>. Institutions are used in combination with roles
/// and applications to define user permissions through <see cref="IUserApiAccess"/>.
/// A special "all institutions" concept exists where a <c>null</c> institution ID in a role
/// assignment means the role applies across all institutions.
/// </remarks>
public interface IInstitutionApiAccess
{
    /// <summary>
    /// Retrieves all institutions from the Authorization Service.
    /// </summary>
    /// <returns>
    /// An array of all <see cref="Institution"/> entities in the system. Returns an empty array
    /// if no institutions exist.
    /// </returns>
    /// <remarks>
    /// Calls <c>GET api/authorizations/institutions</c>. Note that this does not include
    /// the special "all institutions" entry (ID=0); use
    /// <code>Managers.AuthManager.Interfaces.IInstitutionManager.GetInstitutionsWithAllEntryAsync</code>
    /// if you need that entry for UI dropdown binding.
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
    /// <remarks>
    /// Calls <c>GET api/authorizations/institution/{institutionId}</c>.
    /// </remarks>
    Task<Institution?> GetInstitutionAsync(long institutionId);

    /// <summary>
    /// Creates new institutions and updates existing institutions in a single operation.
    /// </summary>
    /// <param name="newInst">
    /// Array of new <see cref="Institution"/> entities to create. These should have no ID
    /// or an ID of 0.
    /// </param>
    /// <param name="updateInst">
    /// Array of existing <see cref="Institution"/> entities to update. These must have valid IDs.
    /// </param>
    /// <param name="issuedBy">
    /// The identifier of the user performing this operation, typically the current
    /// user's national ID for audit purposes.
    /// </param>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// <remarks>
    /// Calls <c>POST api/authorizations/institution/upsert</c>. If both arrays are empty,
    /// no API call is made. This method does not return the created/updated institutions;
    /// call <see cref="GetInstitutionsAsync"/> afterward to retrieve the current state.
    /// </remarks>
    Task UpsertInstitutionsAsync(Institution[] newInst, Institution[] updateInst, string? issuedBy);
}
