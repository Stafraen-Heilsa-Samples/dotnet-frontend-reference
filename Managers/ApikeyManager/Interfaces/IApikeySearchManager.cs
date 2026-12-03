using Directorate.Health.Authorization.Contracts.Apikeys;

namespace Directorate.Health.AuthorizationUI.Managers.ApikeyManager.Interfaces;

/// <summary>
/// Provides read-only operations for searching and retrieving API keys.
/// This interface follows the CQRS pattern, separating read operations from
/// write operations handled by <see cref="IApikeyEditorManager"/>.
/// </summary>
/// <remarks>
/// Implementations coordinate with the Repositories layer through
/// <see cref="DataAccess.AuthorizationServiceApiAccess.Apikeys.Interfaces.IApikeyApiAccess"/>.
/// This separation allows for optimized read paths and clearer responsibility boundaries.
/// </remarks>
public interface IApikeySearchManager
{
    /// <summary>
    /// Retrieves all API keys from the Authorization Service.
    /// </summary>
    /// <returns>
    /// An array of all <see cref="Apikey"/> entities in the system. Returns an empty array
    /// if no API keys exist.
    /// </returns>
    /// <remarks>
    /// The returned API keys include their associated scopes and settings.
    /// This method is typically used for administrative listing and should be
    /// used with caution in large deployments.
    /// </remarks>
    Task<Apikey[]> GetApikeysAsync();

    /// <summary>
    /// Searches for API keys matching the specified query string.
    /// </summary>
    /// <param name="searchQuery">
    /// The search term to match against API key properties. The search is performed
    /// server-side and may match against Authority, Environment, SystemName, or Description.
    /// Pass <c>null</c> or empty string to return all API keys.
    /// </param>
    /// <returns>
    /// An array of <see cref="Apikey"/> entities matching the search criteria.
    /// Returns an empty array if no matches are found.
    /// </returns>
    /// <remarks>
    /// The exact matching behavior is determined by the Authorization Service backend.
    /// </remarks>
    Task<Apikey[]> SearchApikeysAsync(string? searchQuery);

    /// <summary>
    /// Retrieves a single API key by its unique identifier.
    /// </summary>
    /// <param name="apikeyId">The unique identifier of the API key to retrieve.</param>
    /// <returns>
    /// The <see cref="Apikey"/> entity if found, or <c>null</c> if no API key exists
    /// with the specified ID.
    /// </returns>
    /// <remarks>
    /// The returned API key includes its associated scopes and settings with full details.
    /// </remarks>
    Task<Apikey?> GetApikeyAsync(long apikeyId);
}
