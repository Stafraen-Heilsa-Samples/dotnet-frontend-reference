using Directorate.Health.Authorization.Contracts.Apikeys;
using Directorate.Health.AuthorizationUI.Core.Providers.Interfaces.Providers;
using Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Apikeys.Interfaces;
using Directorate.Health.AuthorizationUI.Managers.ApikeyManager.Interfaces;
using Microsoft.Extensions.Logging;

namespace Directorate.Health.AuthorizationUI.Managers.ApikeyManager;

/// <inheritdoc />
public class ApikeySettingManager(
    ILogger<ApikeySettingManager> logger,
    IApikeySettingsApiAccess apikeySettingsApiAccess,
    IAuthenticatedUserProvider authenticatedUserProvider)
    : IApikeySettingManager
{
    /// <inheritdoc />
    public async Task<SettingType[]> GetSettingsAsync()
    {
        logger.LogInformation("Getting settings");
        return await apikeySettingsApiAccess.GetSettingsAsync();
    }

    /// <inheritdoc />
    public async Task<SettingType?> GetSettingAsync(long settingId)
    {
        return await apikeySettingsApiAccess.GetSettingAsync(settingId);
    }

    /// <inheritdoc />
    public async Task<SettingType[]?> UpdateAndCreateSettingsAsync(SettingType[] editSettings, SettingType[] newSettings)
    {
        // Iterate all scopes that were sent in and perform an update or create for them
        // Check if their name collide
        var uniqueNewSettings = newSettings.Where(x => !editSettings.Any(a => a.Name!.Equals(x.Name, StringComparison.OrdinalIgnoreCase)))
                                         .ToArray();

        // Update all settings
        await apikeySettingsApiAccess.UpsertSettingsAsync(uniqueNewSettings, editSettings, authenticatedUserProvider.UserName);

        // Get all the settings from the database again
        return await apikeySettingsApiAccess.GetSettingsAsync();
    }
}
