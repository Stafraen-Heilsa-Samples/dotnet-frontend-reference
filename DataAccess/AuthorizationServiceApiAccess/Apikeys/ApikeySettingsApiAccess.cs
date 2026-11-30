using System.Net.Http.Json;
using Directorate.Health.Authorization.Contracts.Apikeys;
using Directorate.Health.Authorization.Contracts.Requests.Apikeys.Settings;
using Directorate.Health.Authorization.Contracts.Responses.Apikeys.Settings;
using Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Apikeys.Interfaces;
using Directorate.Health.Library.HttpExtensions;
using Microsoft.Extensions.Logging;

namespace Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Apikeys;

/// <inheritdoc />
public class ApikeySettingsApiAccess(
    ILogger<ApikeySettingsApiAccess> logger,
    IHttpClientFactory httpClientFactory)
    : IApikeySettingsApiAccess
{
    private readonly HttpClient httpClient = httpClientFactory.CreateClient(Constants.HttpClientName);

    /// <inheritdoc />
    public async Task<SettingType[]> GetSettingsAsync()
    {
        logger.LogInformation("Getting all settings from auth api");
        var response = await httpClient.GetFromJsonAsync<GetSettingsResponse>("api/apikeys/settings/");
        return response?.Settings ?? [];
    }

    /// <inheritdoc />
    public async Task<SettingType?> GetSettingAsync(long settingId)
    {
        logger.LogInformation("Getting setting {SettingId}", settingId);
        var response = await httpClient.GetFromJsonAsync<GetSettingsResponse>("api/apikeys/setting/" + settingId);
        return response?.Settings?.FirstOrDefault();
    }

    /// <inheritdoc />
    public async Task UpsertSettingsAsync(SettingType[] settingsToCreate, SettingType[] settingsToUpdate, string? issuedBy)
    {
        if (settingsToCreate.Length <= 0 && settingsToUpdate.Length <= 0)
        {
            return;
        }

        logger.LogInformation("Upserting settings, creating {NewCount} and updating {UpdateCount} scopes", settingsToCreate.Length, settingsToUpdate.Length);
        var httpResponse = await httpClient.PostAsJsonAsync("api/apikeys/settings/upsert",
                                                            new UpsertSettingRequest()
                                                            {
                                                                CreateSettings = settingsToCreate,
                                                                UpdateSettings = settingsToUpdate,
                                                                IssuedBy = issuedBy,
                                                            });
        await httpResponse.EnsureSuccessAsync();
    }
}
