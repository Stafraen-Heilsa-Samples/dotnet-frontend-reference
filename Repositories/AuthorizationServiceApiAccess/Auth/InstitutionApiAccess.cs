using System.Net.Http.Json;
using Directorate.Health.Authorization.Contracts.Authorization.Institutions;
using Directorate.Health.Authorization.Contracts.Requests.Authorization.Institutions;
using Directorate.Health.Authorization.Contracts.Responses.Authorization.Institutions;
using Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Auth.Interfaces;
using Directorate.Health.Library.HttpExtensions;
using Microsoft.Extensions.Logging;

namespace Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Auth;

/// <inheritdoc />
public class InstitutionApiAccess(
    ILogger<InstitutionApiAccess> logger,
    IHttpClientFactory httpClientFactory)
    : IInstitutionApiAccess
{
    private readonly HttpClient httpClient = httpClientFactory.CreateClient(Constants.HttpClientName);

    /// <inheritdoc />
    public async Task<Institution[]> GetInstitutionsAsync()
    {
        logger.LogInformation("Getting all institutions");
        var response = await httpClient.GetFromJsonAsync<GetInstitutionsResponse>($"api/authorizations/institutions");
        return response?.Institutions ?? [];
    }

    /// <inheritdoc />
    public async Task<Institution?> GetInstitutionAsync(long institutionId)
    {
        logger.LogInformation("Getting institution by id {InstitutionId}", institutionId);
        var response = await httpClient.GetFromJsonAsync<GetInstitutionsResponse>($"api/authorizations/institution/{institutionId}");
        return response?.Institutions?.Length is <= 0 ? null : response?.Institutions?[0];
    }

    /// <inheritdoc />
    public async Task UpsertInstitutionsAsync(Institution[] newInst, Institution[] updateInst, string? issuedBy)
    {
        if (newInst.Length <= 0 && updateInst.Length <= 0)
        {
            return;
        }

        logger.LogInformation("Upserting institutions, creating {NewCount} and updating {UpdateCount} institutions", newInst.Length, updateInst.Length);
        var httpResponse = await httpClient.PostAsJsonAsync("api/authorizations/institution/upsert",
                                                            new UpsertInstitutionRequest()
                                                            {
                                                                CreateInstitutions = newInst,
                                                                UpdateInstitutions = updateInst,
                                                                IssuedBy = issuedBy,
                                                            });
        await httpResponse.EnsureSuccessAsync();
    }
}
