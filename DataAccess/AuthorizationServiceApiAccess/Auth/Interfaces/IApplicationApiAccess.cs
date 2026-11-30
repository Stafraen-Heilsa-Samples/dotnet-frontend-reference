using Directorate.Health.Authorization.Contracts.Authorization.Applications;

namespace Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Auth.Interfaces;

/// <summary>
/// Provides low-level HTTP API access to application-related endpoints in the Authorization Service.
/// Applications represent the systems or services that users can be granted access to.
/// </summary>
/// <remarks>
/// Implementations make HTTP calls to the Authorization Service API endpoints under
/// <c>api/authorizations/application*</c>. Applications are used in combination with roles
/// and institutions to define user permissions through <see cref="IUserApiAccess"/>.
/// </remarks>
public interface IApplicationApiAccess
{
    /// <summary>
    /// Retrieves all applications from the Authorization Service.
    /// </summary>
    /// <returns>
    /// An array of all <see cref="Application"/> entities in the system. Returns an empty array
    /// if no applications exist.
    /// </returns>
    /// <remarks>
    /// Calls <c>GET api/authorizations/applications</c>. The returned applications are used
    /// to populate dropdown selections when assigning roles to users.
    /// </remarks>
    Task<Application[]> GetApplicationsAsync();

    /// <summary>
    /// Retrieves a single application by its unique identifier.
    /// </summary>
    /// <param name="applicationId">The unique identifier of the application to retrieve.</param>
    /// <returns>
    /// The <see cref="Application"/> entity if found, or <c>null</c> if no application exists
    /// with the specified ID.
    /// </returns>
    /// <remarks>
    /// Calls <c>GET api/authorizations/application/{applicationId}</c>.
    /// </remarks>
    Task<Application?> GetApplicationAsync(long applicationId);

    /// <summary>
    /// Creates new applications and updates existing applications in a single operation.
    /// </summary>
    /// <param name="newApps">
    /// Array of new <see cref="Application"/> entities to create. These should have no ID
    /// or an ID of 0.
    /// </param>
    /// <param name="updateApps">
    /// Array of existing <see cref="Application"/> entities to update. These must have valid IDs.
    /// </param>
    /// <param name="issuedBy">
    /// The identifier of the user performing this operation, typically the current
    /// user's national ID for audit purposes.
    /// </param>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// <remarks>
    /// Calls <c>POST api/authorizations/application/upsert</c>. If both arrays are empty,
    /// no API call is made. This method does not return the created/updated applications;
    /// call <see cref="GetApplicationsAsync"/> afterward to retrieve the current state.
    /// </remarks>
    Task UpsertApplicationsAsync(Application[] newApps, Application[] updateApps, string? issuedBy);
}
