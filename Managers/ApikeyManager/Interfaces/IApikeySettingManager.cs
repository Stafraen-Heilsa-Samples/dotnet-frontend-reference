using Directorate.Health.Authorization.Contracts.Apikeys;

namespace Directorate.Health.AuthorizationUI.Managers.ApikeyManager.Interfaces;

/// <summary>
/// Provides business logic operations for managing API key setting types in the Authorization UI.
/// Setting types define the configuration keys that can be associated with API keys, allowing
/// key-value pairs to be attached to each API key for custom configuration.
/// </summary>
/// <remarks>
/// Implementations coordinate with the Repositories layer through
/// <see cref="DataAccess.AuthorizationServiceApiAccess.Apikeys.Interfaces.IApikeySettingsApiAccess"/>
/// and automatically populate audit fields (IssuedBy) using the current authenticated user.
/// Setting types define the available configuration keys; actual values are stored as
/// <see cref="SettingInfo"/> instances on individual API keys.
/// </remarks>
public interface IApikeySettingManager
{
    /// <summary>
    /// Retrieves all available setting types from the Authorization Service.
    /// </summary>
    /// <returns>
    /// An array of all <see cref="SettingType"/> entities in the system. Returns an empty array
    /// if no setting types exist.
    /// </returns>
    /// <remarks>
    /// The returned setting types are used to populate dropdown selections when configuring
    /// API key settings in the UI.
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
    Task<SettingType?> GetSettingAsync(long settingId);

    /// <summary>
    /// Creates new setting types and updates existing setting types in a single operation.
    /// </summary>
    /// <param name="editSettings">
    /// Array of existing <see cref="SettingType"/> entities to update. These must have valid IDs.
    /// </param>
    /// <param name="newSettings">
    /// Array of new <see cref="SettingType"/> entities to create. These should have no ID
    /// or an ID of 0.
    /// </param>
    /// <returns>
    /// The complete array of setting types after the operation, or <c>null</c> if the operation fails.
    /// </returns>
    /// <remarks>
    /// The IssuedBy field is automatically populated from the current authenticated user.
    /// After the upsert operation, the method retrieves and returns the current state of all setting types.
    /// </remarks>
    Task<SettingType[]?> UpdateAndCreateSettingsAsync(SettingType[] editSettings, SettingType[] newSettings);
}
