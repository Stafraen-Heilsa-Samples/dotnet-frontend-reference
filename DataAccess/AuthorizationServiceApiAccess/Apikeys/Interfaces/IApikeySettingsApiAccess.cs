using Directorate.Health.Authorization.Contracts.Apikeys;

namespace Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Apikeys.Interfaces;

/// <summary>
/// Provides low-level HTTP API access to API key setting type endpoints in the Authorization Service.
/// Setting types define the configuration keys that can be associated with API keys, allowing
/// key-value pairs to be attached to each API key for custom configuration.
/// </summary>
/// <remarks>
/// Implementations make HTTP calls to the Authorization Service API endpoints under
/// <c>api/apikeys/setting*</c>. Setting types define the available configuration keys;
/// actual values are stored as <see cref="SettingInfo"/> instances on individual API keys
/// through <see cref="IApikeyApiAccess"/>. Each setting type has a unique name that
/// identifies the configuration option.
/// </remarks>
public interface IApikeySettingsApiAccess
{
    /// <summary>
    /// Retrieves all available setting types from the Authorization Service.
    /// </summary>
    /// <returns>
    /// An array of all <see cref="SettingType"/> entities in the system. Returns an empty array
    /// if no setting types exist.
    /// </returns>
    /// <remarks>
    /// Calls <c>GET api/apikeys/settings</c>. The returned setting types are used to populate
    /// dropdown selections when configuring API key settings.
    /// </remarks>
    Task<SettingType[]> GetSettingsAsync();

    /// <summary>
    /// Retrieves a single setting type by its unique identifier.
    /// </summary>
    /// <param name="settingId">The unique identifier of the setting type to retrieve.</param>
    /// <returns>
    /// The <see cref="SettingType"/> entity if found, or <c>null</c> if no setting type exists
    /// with the specified ID.
    /// </returns>
    /// <remarks>
    /// Calls <c>GET api/apikeys/setting/{settingId}</c>.
    /// </remarks>
    Task<SettingType?> GetSettingAsync(long settingId);

    /// <summary>
    /// Creates new setting types and updates existing setting types in a single operation.
    /// </summary>
    /// <param name="settingsToCreate">
    /// Array of new <see cref="SettingType"/> entities to create. These should have no ID
    /// or an ID of 0.
    /// </param>
    /// <param name="settingsToUpdate">
    /// Array of existing <see cref="SettingType"/> entities to update. These must have valid IDs.
    /// </param>
    /// <param name="issuedBy">
    /// The identifier of the user performing this operation, typically the current
    /// user's national ID for audit purposes.
    /// </param>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// <remarks>
    /// Calls <c>POST api/apikeys/setting/upsert</c>. If both arrays are empty,
    /// no API call is made. This method does not return the created/updated setting types;
    /// call <see cref="GetSettingsAsync"/> afterward to retrieve the current state.
    /// </remarks>
    Task UpsertSettingsAsync(SettingType[] settingsToCreate, SettingType[] settingsToUpdate, string? issuedBy);
}
