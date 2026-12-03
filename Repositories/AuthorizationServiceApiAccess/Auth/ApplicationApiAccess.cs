using System.Net.Http.Json;
using Directorate.Health.Authorization.Contracts.Authorization.Applications;
using Directorate.Health.Authorization.Contracts.Requests.Authorization.Applications;
using Directorate.Health.Authorization.Contracts.Requests.Authorization.Institutions;
using Directorate.Health.Authorization.Contracts.Responses.Authorization.Applications;
using Directorate.Health.Authorization.Contracts.Responses.Authorization.Users;
using Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Auth.Interfaces;
using Directorate.Health.Library.HttpExtensions;
using Microsoft.Extensions.Logging;

namespace Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Auth;

/// <inheritdoc />
public class ApplicationApiAccess(
    ILogger<ApplicationApiAccess> logger,
    IHttpClientFactory httpClientFactory) : IApplicationApiAccess
{
    private readonly HttpClient httpClient = httpClientFactory.CreateClient(Constants.HttpClientName);

    /// <inheritdoc />
    public async Task<Application[]> GetApplicationsAsync()
    {
        logger.LogInformation("Getting all applications");
        var response = await httpClient.GetFromJsonAsync<GetApplicationsResponse>($"api/authorizations/applications");
        return response?.Applications ?? [];
    }

    /// <inheritdoc />
    public async Task<Application?> GetApplicationAsync(long applicationId)
    {
        logger.LogInformation("Getting application by id {ApplicationId}", applicationId);
        var response = await httpClient.GetFromJsonAsync<GetApplicationsResponse>($"api/authorizations/application/{applicationId}");
        return response?.Applications?.Length is <= 0 ? null : response?.Applications?[0];
    }

    /// <inheritdoc />
    public async Task UpsertApplicationsAsync(Application[] newApps, Application[] updateApps, string? issuedBy)
    {
        if (newApps.Length <= 0 && updateApps.Length <= 0)
        {
            return;
        }

        logger.LogInformation("Upserting applications, creating {NewCount} and updating {UpdateCount} applications", newApps.Length, updateApps.Length);
        var httpResponse = await httpClient.PostAsJsonAsync("api/authorizations/application/upsert",
                                                            new UpsertApplicationRequest()
                                                            {
                                                                CreateApplications = newApps,
                                                                UpdateApplications = updateApps,
                                                                IssuedBy = issuedBy,
                                                            });
        await httpResponse.EnsureSuccessAsync();
    }
}
