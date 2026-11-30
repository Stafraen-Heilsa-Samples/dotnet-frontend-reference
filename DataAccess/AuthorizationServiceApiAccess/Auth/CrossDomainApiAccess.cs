using System.Net.Http.Json;
using Directorate.Health.Authorization.Contracts.Requests.Authorization.CrossDomain;
using Directorate.Health.Authorization.Contracts.Responses.Authorization;
using Directorate.Health.Authorization.Contracts.Responses.Authorization.CrossDomain;
using Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Auth.Interfaces;
using Directorate.Health.Library.HttpExtensions;
using Microsoft.Extensions.Logging;

namespace Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Auth;

/// <inheritdoc />
public class CrossDomainApiAccess(
    IHttpClientFactory httpClientFactory,
    ILogger<CrossDomainApiAccess> logger)
    : ICrossDomainApiAccess
{
    private readonly HttpClient httpClient = httpClientFactory.CreateClient(Constants.HttpClientName);

    /// <inheritdoc />
    public async Task<CrossDomainRegistrationResponse[]> GetRegistrationsAsync()
    {
        var response = await httpClient.GetFromJsonAsync<GetCrossDomainRegistrationsResponse>("api/crossdomain/registrations");
        return response?.Registrations ?? [];
    }

    /// <inheritdoc />
    public async Task<CrossDomainRegistrationResponse?> GetRegistrationAsync(long registrationId)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(registrationId, 0);
        var response = await httpClient.GetFromJsonAsync<GetCrossDomainRegistrationsResponse>($"api/crossdomain/registrations/{registrationId}");
        return response?.Registrations?.FirstOrDefault();
    }

    /// <inheritdoc />
    public async Task<CrossDomainRegistrationResponse?> CreateRegistrationAsync(
        long tokenExchangeId,
        string applicationId,
        string redirectUri,
        int redirectMode,
        int codeTtlSeconds,
        int clockSkewSeconds,
        bool enabled,
        string? description,
        string? issuedBy)
    {
        var httpResponse = await httpClient.PostAsJsonAsync(
            "api/crossdomain/registrations",
            new CreateCrossDomainRegistrationRequest
            {
                TokenExchangeId = checked((int)tokenExchangeId),
                ApplicationId = applicationId,
                RedirectUri = redirectUri,
                RedirectMode = (RedirectMode)redirectMode,
                CodeTtlSeconds = codeTtlSeconds,
                ClockSkewSeconds = clockSkewSeconds,
                Enabled = enabled,
                Description = description,
                IssuedBy = issuedBy,
            });
        await httpResponse.EnsureSuccessAsync();
        var response = await httpResponse.Content.ReadFromJsonAsync<GetCrossDomainRegistrationsResponse>();
        return response?.Registrations?.FirstOrDefault();
    }

    /// <inheritdoc />
    public async Task<CrossDomainRegistrationResponse?> UpdateRegistrationAsync(
        long registrationId,
        string applicationId,
        string redirectUri,
        int redirectMode,
        int codeTtlSeconds,
        int clockSkewSeconds,
        bool enabled,
        string? description,
        string? issuedBy)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(registrationId, 0);
        var httpResponse = await httpClient.PutAsJsonAsync(
            $"api/crossdomain/registrations/{registrationId}",
            new UpdateCrossDomainRegistrationRequest
            {
                Id = registrationId,
                ApplicationId = applicationId,
                RedirectUri = redirectUri,
                RedirectMode = (RedirectMode)redirectMode,
                CodeTtlSeconds = codeTtlSeconds,
                ClockSkewSeconds = clockSkewSeconds,
                Enabled = enabled,
                Description = description,
                IssuedBy = issuedBy,
            });
        await httpResponse.EnsureSuccessAsync();
        var response = await httpResponse.Content.ReadFromJsonAsync<GetCrossDomainRegistrationsResponse>();
        return response?.Registrations?.FirstOrDefault();
    }

    /// <inheritdoc />
    public async Task<bool> DeleteRegistrationAsync(long registrationId)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(registrationId, 0);
        logger.LogInformation("Deleting CrossDomainRegistration {RegistrationId}", registrationId);
        var httpResponse = await httpClient.DeleteAsync($"api/crossdomain/registrations/{registrationId}");
        if (httpResponse.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return false;
        }

        await httpResponse.EnsureSuccessAsync();
        return true;
    }
}
