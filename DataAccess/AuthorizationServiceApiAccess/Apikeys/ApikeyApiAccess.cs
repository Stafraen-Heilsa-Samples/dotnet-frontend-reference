using System.Net.Http.Json;
using Directorate.Health.Authorization.Contracts.Apikeys;
using Directorate.Health.Authorization.Contracts.Requests.Apikeys;
using Directorate.Health.Authorization.Contracts.Responses.Apikeys;
using Directorate.Health.AuthorizationUI.Core.Configuration.Exceptions;
using Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Apikeys.Interfaces;
using Directorate.Health.Library.HttpExtensions;
using Directorate.Health.Library.StandardProviders.Interfaces.Transformers;
using Microsoft.Extensions.Logging;

namespace Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Apikeys;

/// <inheritdoc />
public class ApikeyApiAccess(
    ILogger<ApikeyApiAccess> logger,
    IHttpClientFactory httpClientFactory,
    IDateTransformer dateTransformer)
    : IApikeyApiAccess
{
    private readonly HttpClient httpClient = httpClientFactory.CreateClient(Constants.HttpClientName);

    /// <inheritdoc />
    public async Task<Apikey[]> GetApikeysAsync()
    {
        logger.LogInformation("Getting apikeys");
        var response = await httpClient.GetFromJsonAsync<GetApikeysResponse>("api/apikeys/");
        return response?.Apikeys ?? [];
    }

    /// <inheritdoc />
    public async Task<Apikey[]> SearchApikeysAsync(string? searchQuery)
    {
        logger.LogInformation("Searching apikeys with Query {SearchQuery}", searchQuery);
        var httpResponse = await this.httpClient.PostAsJsonAsync(
                                                                 "api/apikeys/search",
                                                                 new SearchApikeysRequest()
                                                                 {
                                                                     Query = searchQuery,
                                                                 });
        await httpResponse.EnsureSuccessAsync();
        var response = await httpResponse.Content.ReadFromJsonAsync<GetApikeysResponse>();
        return response?.Apikeys ?? [];
    }

    /// <inheritdoc />
    public async Task<Apikey?> GetApikeyAsync(long apikeyId)
    {
        var response = await httpClient.GetFromJsonAsync<GetApikeysResponse>("api/apikey/" + apikeyId);
        return response?.Apikeys?.FirstOrDefault();
    }

    /// <inheritdoc />
    public async Task<Apikey?> UpdateApiKeyAsync(long apiKeyId, DateTimeOffset? expiry = null, bool? enabled = null, string? description = null, SettingInfo[]? settings = null, long[]? scopes = null)
    {
        logger.LogInformation("Updating Apikey {ApikeyId} with new values expiry={ApikeyExpiry}, enabled={ApikeyEnabled}, description={ApikeyDescription}", apiKeyId, expiry, enabled, description);
        var httpResponse = await this.httpClient.PostAsJsonAsync(
                                                             "api/apikey/update",
                                                             new UpdateApikeyRequest
                                                             {
                                                                 ApikeyId = apiKeyId,
                                                                 Enabled = enabled,
                                                                 Expiry = expiry == null ? null : dateTransformer.ToIso8610(expiry.Value),
                                                                 Description = description,
                                                                 Settings = settings,
                                                                 Scopes = scopes,
                                                             });
        await httpResponse.EnsureSuccessAsync();
        var response = await httpResponse.Content.ReadFromJsonAsync<GetApikeysResponse>();
        if (response?.Apikeys == null || response.Apikeys.Length == 0)
        {
            throw new ResourceNotFoundException("Unable to update Apikey, no response was returned");
        }

        return response.Apikeys[0];
    }

    /// <inheritdoc />
    public async Task<bool> DeleteApikeyAsync(long apikeyId)
    {
        logger.LogInformation("Deleting Apikey {ApikeyId}", apikeyId);
        var httpResponse = await this.httpClient.DeleteAsync("api/apikey/" + apikeyId);
        if (httpResponse.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return false;
        }

        await httpResponse.EnsureSuccessAsync();
        return true;
    }

    /// <inheritdoc />
    public async Task<Apikey?> CreateApikeyAsync(
        string authority,
        string environment,
        string systemName,
        DateTimeOffset? expires,
        bool? enabled,
        string? description,
        SettingInfo[]? settings,
        long[]? scopeIds)
    {
        logger.LogInformation("Creating new Apikey {ApikeyAuthority}, {ApikeyEnvironment}, {ApikeySystemName} with expiry={ApikeyExpiry}, description={ApikeyDescription}", authority, environment, systemName, expires, description);

        var httpResponse = await this.httpClient.PostAsJsonAsync(
                                                                 "api/apikey/create",
                                                                 new CreateApikeyRequest
                                                                 {
                                                                     Authority = authority,
                                                                     Environment = environment,
                                                                     System = systemName,
                                                                     Expiry = expires == null ? null : dateTransformer.ToIso8610(expires.Value),
                                                                     Description = description,
                                                                     Settings = settings,
                                                                     Scopes = scopeIds,
                                                                 });
        await httpResponse.EnsureSuccessAsync();
        var response = await httpResponse.Content.ReadFromJsonAsync<GetApikeysResponse>();
        if (response?.Apikeys == null || response.Apikeys.Length == 0)
        {
            throw new ResourceNotFoundException("Unable to create Apikey, no response was returned");
        }

        return response.Apikeys[0];
    }
}
