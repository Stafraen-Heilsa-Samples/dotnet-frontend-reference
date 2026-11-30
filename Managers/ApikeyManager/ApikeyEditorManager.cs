using Directorate.Health.Authorization.Contracts.Apikeys;
using Directorate.Health.AuthorizationUI.Core.Configuration;
using Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Apikeys.Interfaces;
using Directorate.Health.AuthorizationUI.Managers.ApikeyManager.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Directorate.Health.AuthorizationUI.Managers.ApikeyManager;

/// <inheritdoc />
public class ApikeyEditorManager(
    IOptions<AuthorizationServiceConfiguration> authServiceConfigurationOptions,
    IApikeyApiAccess apikeyApiAccess) : IApikeyEditorManager
{
    private readonly AuthorizationServiceConfiguration authServiceConfiguration = authServiceConfigurationOptions.Value;

    /// <inheritdoc />
    public bool IsKeyReadonly(string apikeyValue)
    {
        return authServiceConfiguration.Authorization?.EndsWith(apikeyValue) ?? false;
    }

    /// <inheritdoc />
    public async Task<Apikey?> SetApikeyEnabledStateAsync(long apiKeyId, bool enabledState)
    {
        return await apikeyApiAccess.UpdateApiKeyAsync(apiKeyId, enabled: enabledState);
    }

    /// <inheritdoc />
    public async Task<Apikey?> UpdateApikeyAsync(Apikey apikey, IEnumerable<ScopeType> apikeyScopes, IEnumerable<SettingInfo> apikeySettings)
    {
        // Remove duplicates from the lists of scopes and settings, only retain the first element and its values, discard everything else
        var scopesDedup = apikeyScopes.DistinctBy(x => x.Id);
        var settingsDedup = apikeySettings.DistinctBy(x => x.Id);

        return await apikeyApiAccess.UpdateApiKeyAsync(
                                                       apikey.Id,
                                                       apikey.Expires,
                                                       apikey.Enabled,
                                                       apikey.Description,
                                                       settingsDedup.ToArray(),
                                                       scopesDedup?.Select(scope => scope.Id).ToArray());
    }

    /// <inheritdoc />
    public async Task<bool> DeleteApikeyAsync(long apikeyId)
    {
        return await apikeyApiAccess.DeleteApikeyAsync(apikeyId);
    }

    /// <inheritdoc />
    public async Task<Apikey?> CreateApikeyAsync(
        string authority,
        string environment,
        string systemName,
        DateTimeOffset? expires,
        string? description,
        IEnumerable<ScopeType> scopes,
        IEnumerable<SettingInfo> settings)
    {
        // Remove duplicates from the lists of scopes and settings, only retain the first element and its values, discard everything else
        var scopesDedup = scopes.DistinctBy(x => x.Id).Select(scope => scope.Id).ToArray();
        var settingsDedup = settings.DistinctBy(x => x.Id).ToArray();

        // Send in explicit nulls rather than empty lists to avoid empty lists in the JSON message
        return await apikeyApiAccess.CreateApikeyAsync(
                                                       authority,
                                                       environment,
                                                       systemName,
                                                       expires,
                                                       enabled: true,
                                                       description,
                                                       settingsDedup.Length <= 0 ? null : settingsDedup,
                                                       scopesDedup.Length <= 0 ? null : scopesDedup);
    }
}
