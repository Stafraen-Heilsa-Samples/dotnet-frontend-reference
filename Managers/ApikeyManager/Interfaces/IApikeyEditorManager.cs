using Directorate.Health.Authorization.Contracts.Apikeys;

namespace Directorate.Health.AuthorizationUI.Managers.ApikeyManager.Interfaces;

/// <summary>
/// Provides write operations for creating and modifying API keys.
/// This interface follows the CQRS pattern, separating write operations from
/// read operations handled by <see cref="IApikeySearchManager"/>.
/// </summary>
/// <remarks>
/// Implementations coordinate with the Repositories layer through
/// <see cref="DataAccess.AuthorizationServiceApiAccess.Apikeys.Interfaces.IApikeyApiAccess"/>.
/// This interface includes safety checks to prevent users from accidentally
/// disabling or modifying the API key used by the UI itself.
/// </remarks>
public interface IApikeyEditorManager
{
    /// <summary>
    /// Determines whether the specified API key is read-only and cannot be modified.
    /// </summary>
    /// <param name="apikeyValue">The actual API key value (not the ID) to check.</param>
    /// <returns>
    /// <c>true</c> if the API key is read-only and should not be modified;
    /// <c>false</c> if the API key can be edited.
    /// </returns>
    /// <remarks>
    /// This method is a safety feature to prevent users from accidentally disabling
    /// or modifying the API key that the Authorization UI uses to connect to the
    /// backend Authorization Service. Modifying this key could lock administrators
    /// out of the system. The implementation compares the provided key value against
    /// the configured Authorization header value.
    /// </remarks>
    bool IsKeyReadonly(string apikeyValue);

    /// <summary>
    /// Updates only the enabled state of an API key, leaving all other properties unchanged.
    /// </summary>
    /// <param name="apiKeyId">The unique identifier of the API key to update.</param>
    /// <param name="enabledState">
    /// The new enabled state. Set to <c>false</c> to disable the API key,
    /// preventing it from being used for authentication.
    /// </param>
    /// <returns>
    /// The updated <see cref="Apikey"/> entity with refreshed data from the server.
    /// </returns>
    /// <remarks>
    /// This method is useful for quickly enabling or disabling API keys without
    /// modifying other properties. Disabled keys cannot be used for authentication.
    /// </remarks>
    Task<Apikey?> SetApikeyEnabledStateAsync(long apiKeyId, bool enabledState);

    /// <summary>
    /// Updates an existing API key's properties, scopes, and settings.
    /// </summary>
    /// <param name="apikey">
    /// The <see cref="Apikey"/> entity containing updated values. The <c>Id</c> property
    /// identifies which API key to update.
    /// </param>
    /// <param name="apikeyScopes">
    /// The complete set of scopes for the API key. This replaces all existing scope assignments.
    /// </param>
    /// <param name="apikeySettings">
    /// The complete set of settings for the API key. This replaces all existing settings.
    /// </param>
    /// <returns>
    /// The updated <see cref="Apikey"/> entity with refreshed data from the server.
    /// </returns>
    /// <remarks>
    /// Scope and setting updates are all-or-nothing; the provided collections replace
    /// all existing assignments. Pass empty collections to remove all scopes or settings.
    /// </remarks>
    Task<Apikey?> UpdateApikeyAsync(Apikey apikey, IEnumerable<ScopeType> apikeyScopes, IEnumerable<SettingInfo> apikeySettings);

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
    /// <param name="description">
    /// A human-readable description of the API key's purpose, or <c>null</c> if not provided.
    /// </param>
    /// <param name="scopes">
    /// Initial scopes to assign to the API key. Pass an empty collection for no scopes.
    /// </param>
    /// <param name="settings">
    /// Initial settings to associate with the API key. Pass an empty collection for no settings.
    /// </param>
    /// <returns>
    /// The newly created <see cref="Apikey"/> entity with its assigned ID, generated
    /// key value, and populated audit fields.
    /// </returns>
    /// <remarks>
    /// The actual API key value is generated server-side and returned in the response.
    /// The combination of authority, environment, and systemName must be unique in the system.
    /// New API keys are created in an enabled state by default.
    /// </remarks>
    Task<Apikey?> CreateApikeyAsync(string authority, string environment, string systemName, DateTimeOffset? expires, string? description, IEnumerable<ScopeType> scopes, IEnumerable<SettingInfo> settings);

    /// <summary>
    /// Permanently deletes an API key from the system.
    /// </summary>
    /// <param name="apikeyId">The unique identifier of the API key to delete.</param>
    /// <returns>
    /// <c>true</c> if the API key was successfully deleted; <c>false</c> if the API key was not found.
    /// </returns>
    /// <remarks>
    /// This action is irreversible and removes the API key along with all its
    /// associated scopes and settings. The <see cref="IsKeyReadonly"/> check should
    /// be performed before calling this method to prevent deletion of the key
    /// used by this UI application.
    /// </remarks>
    Task<bool> DeleteApikeyAsync(long apikeyId);
}
