using System.Net.Http.Json;
using Directorate.Health.Authorization.Contracts.Apikeys;
using Directorate.Health.Authorization.Contracts.Requests.Apikeys.Scopes;
using Directorate.Health.Authorization.Contracts.Responses.Apikeys.Scopes;
using Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Apikeys.Interfaces;
using Directorate.Health.Library.HttpExtensions;
using Microsoft.Extensions.Logging;

namespace Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Apikeys;

/// <inheritdoc />
public class ApikeyScopeApiAccess(
    ILogger<ApikeyScopeApiAccess> logger,
    IHttpClientFactory httpClientFactory)
    : IApikeyScopeApiAccess
{
    private readonly HttpClient httpClient = httpClientFactory.CreateClient(Constants.HttpClientName);

    /// <inheritdoc />
    public async Task<ScopeType[]> GetScopesAsync()
    {
        logger.LogInformation("Getting all scopes from auth api");
        var response = await httpClient.GetFromJsonAsync<GetScopeResponse>("api/apikeys/scopes/");
        return response?.Scopes ?? [];
    }

    /// <inheritdoc />
    public async Task<ScopeType?> GetScopeAsync(long scopeId)
    {
        logger.LogInformation("Getting scope {ScopeId}", scopeId);
        var response = await httpClient.GetFromJsonAsync<GetScopeResponse>("api/apikeys/scope/" + scopeId);
        return response?.Scopes?.FirstOrDefault();
    }

    /// <inheritdoc />
    public async Task UpsertScopesAsync(ScopeType[] scopesToCreate, ScopeType[] scopesToUpdate, string? issuedBy)
    {
        if (scopesToCreate.Length <= 0 && scopesToUpdate.Length <= 0)
        {
            return;
        }

        logger.LogInformation("Upserting scopes, creating {NewCount} and updating {UpdateCount} scopes", scopesToCreate.Length, scopesToUpdate.Length);
        var httpResponse = await httpClient.PostAsJsonAsync("api/apikeys/scopes/upsert",
                                                            new UpsertScopeRequest()
                                                            {
                                                                CreateScopes = scopesToCreate,
                                                                UpdateScopes = scopesToUpdate,
                                                                IssuedBy = issuedBy,
                                                            });
        await httpResponse.EnsureSuccessAsync();
    }
}
