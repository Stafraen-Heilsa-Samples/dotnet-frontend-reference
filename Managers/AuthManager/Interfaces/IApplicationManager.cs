using System.Collections;
using Directorate.Health.Authorization.Contracts.Authorization.Applications;

namespace Directorate.Health.AuthorizationUI.Managers.AuthManager.Interfaces;

/// <summary>
/// Provides business logic operations for managing applications in the Authorization UI.
/// Applications represent the systems or services that users can be granted access to.
/// </summary>
/// <remarks>
/// Implementations coordinate with the Repositories layer through
/// <see cref="DataAccess.AuthorizationServiceApiAccess.Auth.Interfaces.IApplicationApiAccess"/>
/// and automatically populate audit fields (IssuedBy) using the current authenticated user.
/// Applications are used in combination with roles and institutions to define user permissions.
/// </remarks>
public interface IApplicationManager
{
    /// <summary>
    /// Retrieves all applications from the Authorization Service.
    /// </summary>
    /// <returns>
    /// An array of all <see cref="Application"/> entities in the system. Returns an empty array
    /// if no applications exist.
    /// </returns>
    /// <remarks>
    /// The returned applications are used to populate dropdown selections when assigning
    /// roles to users in the UI.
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
    /// <returns>
    /// The complete array of applications after the operation, or <c>null</c> if the operation fails.
    /// </returns>
    /// <remarks>
    /// The IssuedBy field is automatically populated from the current authenticated user.
    /// After the upsert operation, the method retrieves and returns the current state of all applications.
    /// </remarks>
    Task<Application[]?> UpsertApplicationsAsync(Application[] newApps, Application[] updateApps);
}
