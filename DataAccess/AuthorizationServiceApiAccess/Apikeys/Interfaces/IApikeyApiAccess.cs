using Directorate.Health.Authorization.Contracts.Apikeys;

namespace Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Apikeys.Interfaces;

/// <summary>
/// Provides low-level HTTP API access to API key endpoints in the Authorization Service.
/// API keys are used for system-to-system authentication and authorization, allowing
/// programmatic access to services without user credentials.
/// </summary>
/// <remarks>
/// Implementations make HTTP calls to the Authorization Service API endpoints under
/// <c>api/apikeys/</c>. API keys are identified by a unique combination of Authority,
/// Environment, and SystemName, which together form the key's identity. Each API key
/// can have associated scopes (permissions) and settings (configuration key-value pairs).
/// </remarks>
public interface IApikeyApiAccess
{
    /// <summary>
    /// Retrieves all API keys from the Authorization Service.
    /// </summary>
    /// <returns>
    /// An array of all <see cref="Apikey"/> entities in the system. Returns an empty array
    /// if no API keys exist.
    /// </returns>
    /// <remarks>
    /// Calls <c>GET api/apikeys/</c>. The returned API keys include their associated
    /// scopes and settings. This method is typically used for administrative listing
    /// and should be used with caution in large deployments.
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
    /// Calls <c>POST api/apikeys/search</c> with the query in the request body.
    /// The exact matching behavior is determined by the Authorization Service backend.
    /// </remarks>
    Task<Apikey[]> SearchApikeysAsync(string? searchQuery);

    /// <summary>
    /// Updates an existing API key's properties in the Authorization Service.
    /// </summary>
    /// <param name="apiKeyId">The unique identifier of the API key to update.</param>
    /// <param name="expiry">
    /// The new expiration date/time, or <c>null</c> to leave unchanged.
    /// Setting to a past date effectively disables the key.
    /// </param>
    /// <param name="enabled">
    /// The new enabled state, or <c>null</c> to leave unchanged.
    /// Disabled keys cannot be used for authentication.
    /// </param>
    /// <param name="description">
    /// The new description, or <c>null</c> to leave unchanged.
    /// </param>
    /// <param name="settings">
    /// The complete set of settings for the API key, or <c>null</c> to leave unchanged.
    /// When provided, this replaces all existing settings.
    /// </param>
    /// <param name="scopes">
    /// The complete set of scope IDs for the API key, or <c>null</c> to leave unchanged.
    /// When provided, this replaces all existing scope assignments.
    /// </param>
    /// <returns>
    /// The updated <see cref="Apikey"/> entity with refreshed data from the server.
    /// </returns>
    /// <remarks>
    /// Calls <c>POST api/apikeys/update</c>. Only non-null parameters are included
    /// in the update request. Settings and scopes updates are all-or-nothing; passing
    /// arrays replaces all existing assignments.
    /// </remarks>
    Task<Apikey?> UpdateApiKeyAsync(long apiKeyId, DateTimeOffset? expiry = null, bool? enabled = null, string? description = null, SettingInfo[]? settings = null, long[]? scopes = null);

    /// <summary>
    /// Retrieves a single API key by its unique identifier.
    /// </summary>
    /// <param name="apikeyId">The unique identifier of the API key to retrieve.</param>
    /// <returns>
    /// The <see cref="Apikey"/> entity if found, or <c>null</c> if no API key exists
    /// with the specified ID.
    /// </returns>
    /// <remarks>
    /// Calls <c>GET api/apikeys/{apikeyId}</c>. The returned API key includes its
    /// associated scopes and settings with full details.
    /// </remarks>
    Task<Apikey?> GetApikeyAsync(long apikeyId);

    /// <summary>
    /// Creates a new API key in the Authorization Service.
    /// </summary>
    /// <param name="authority">
    /// The authority component of the API key identity. Together with environment
    /// and systemName, forms a unique identifier. Cannot contain forward slashes.
    /// </param>
    /// <param name="environment">
    /// The environment component (e.g., "production", "staging", "development").
    /// Together with authority and systemName, forms a unique identifier.
    /// Cannot contain forward slashes.
    /// </param>
    /// <param name="systemName">
    /// The system name component identifying the consuming system.
    /// Together with authority and environment, forms a unique identifier.
    /// Cannot contain forward slashes.
    /// </param>
    /// <param name="expires">
    /// The expiration date/time for the API key, or <c>null</c> for no expiration.
    /// </param>
    /// <param name="enabled">
    /// Whether the API key should be active upon creation, or <c>null</c> for default (enabled).
    /// </param>
    /// <param name="description">
    /// A human-readable description of the API key's purpose, or <c>null</c> if not provided.
    /// </param>
    /// <param name="settings">
    /// Initial settings to associate with the API key, or <c>null</c> for no settings.
    /// </param>
    /// <param name="scopeIds">
    /// Initial scope IDs to assign to the API key, or <c>null</c> for no scopes.
    /// </param>
    /// <returns>
    /// The newly created <see cref="Apikey"/> entity with its assigned ID, generated
    /// key value, and populated audit fields.
    /// </returns>
    /// <remarks>
    /// Calls <c>POST api/apikeys/create</c>. The actual API key value is generated
    /// server-side and returned in the response. The combination of authority,
    /// environment, and systemName must be unique in the system.
    /// </remarks>
    Task<Apikey?> CreateApikeyAsync(string authority, string environment, string systemName, DateTimeOffset? expires, bool? enabled, string? description, SettingInfo[]? settings, long[]? scopeIds);

    /// <summary>
    /// Permanently deletes an API key from the Authorization Service.
    /// </summary>
    /// <param name="apikeyId">The unique identifier of the API key to delete.</param>
    /// <returns>
    /// <c>true</c> if the API key was successfully deleted; <c>false</c> if the API key was not found.
    /// </returns>
    /// <remarks>
    /// Calls <c>DELETE api/apikey/{apikeyId}</c>. This permanently removes the API key and all
    /// its associated scopes and settings. This action cannot be undone.
    /// </remarks>
    Task<bool> DeleteApikeyAsync(long apikeyId);
}
