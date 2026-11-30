using System.Net.Http.Json;
using Directorate.Health.Authorization.Contracts.Authorization.Roles;
using Directorate.Health.Authorization.Contracts.Requests.Authorization.Roles;
using Directorate.Health.Authorization.Contracts.Responses.Authorization.Roles;
using Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Auth.Interfaces;
using Directorate.Health.Library.HttpExtensions;
using Microsoft.Extensions.Logging;

namespace Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Auth;

/// <inheritdoc />
public class RoleApiAccess(
    ILogger<RoleApiAccess> logger,
    IHttpClientFactory httpClientFactory)
    : IRoleApiAccess
{
    private readonly HttpClient httpClient = httpClientFactory.CreateClient(Constants.HttpClientName);

    /// <inheritdoc />
    public async Task<Role[]> GetRolesAsync()
    {
        logger.LogInformation("Getting all roles");
        var response = await httpClient.GetFromJsonAsync<GetRolesResponse>($"api/authorizations/roles");
        return response?.Roles ?? [];
    }

    /// <inheritdoc />
    public async Task<Role?> GetRoleAsync(long roleId)
    {
        logger.LogInformation("Getting role by id {RoleId}", roleId);
        var response = await httpClient.GetFromJsonAsync<GetRolesResponse>($"api/authorizations/role/{roleId}");
        return response?.Roles?.Length is <= 0 ? null : response?.Roles?[0];
    }

    /// <inheritdoc />
    public async Task UpsertRolesAsync(Role[] newRoles, Role[] updateRoles, string? issuedBy)
    {
        if (newRoles.Length <= 0 && updateRoles.Length <= 0)
        {
            return;
        }

        logger.LogInformation("Upserting roles, creating {NewCount} and updating {UpdateCount} scopes", newRoles.Length, updateRoles.Length);
        var httpResponse = await httpClient.PostAsJsonAsync("api/authorizations/role/upsert",
                                                            new UpsertRoleRequest()
                                                            {
                                                                CreateRoles = newRoles,
                                                                UpdateRoles = updateRoles,
                                                                IssuedBy = issuedBy,
                                                            });
        await httpResponse.EnsureSuccessAsync();
    }
}
