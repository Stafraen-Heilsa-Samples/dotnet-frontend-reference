using System.Net.Http.Json;
using Directorate.Health.Authorization.Contracts.Authorization.Tokens;
using Directorate.Health.Authorization.Contracts.Requests.Authorization.Tokens;
using Directorate.Health.Authorization.Contracts.Responses.Authorization.Tokens;
using Directorate.Health.AuthorizationUI.Core.Configuration.Exceptions;
using Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Auth.Interfaces;
using Directorate.Health.Library.HttpExtensions;
using Microsoft.Extensions.Logging;

namespace Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Auth;

/// <inheritdoc />
public class TokenExchangeApiAccess(
    IHttpClientFactory httpClientFactory,
    ILogger<TokenExchangeApiAccess> logger)
    : ITokenExchangeApiAccess
{
    private readonly HttpClient httpClient = httpClientFactory.CreateClient(Constants.HttpClientName);

    /// <inheritdoc />
    public async Task<TokenExchange[]> GetTokenExchangesAsync()
    {
        var response = await httpClient.GetFromJsonAsync<GetTokenExchangesResponse>($"api/authorizations/tokens");
        return response?.TokenExchanges ?? [];
    }

    /// <inheritdoc />
    public async Task<TokenExchange?> GetTokenExchangeAsync(long tokenExchangeId)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(tokenExchangeId, 0);
        var response = await httpClient.GetFromJsonAsync<GetTokenExchangesResponse>($"api/authorizations/tokens/{tokenExchangeId}");
        return response?.TokenExchanges?.FirstOrDefault();
    }

    /// <inheritdoc />
    public async Task<TokenExchange?> UpdateTokenExchangeAsync(long tokenExchangeId,
                                                         string? name = null,
                                                         string? description = null,
                                                         TokenExchangeType? exchangeType = null,
                                                         string? jwksUrl = null,
                                                         int? jwksRetentionHours = null,
                                                         string? jwtNationalIdClaimName = null,
                                                         string? jwtIssuer = null,
                                                         string? jwtAudience = null,
                                                         bool? enabled = null,
                                                         string? updatedBy = null,
                                                         string? updateReason = null,
                                                         long[]? applicationIds = null,
                                                         string? jwtPatientNationalIdClaimName = null,
                                                         string? jwtUiLanguageClaimName = null)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(tokenExchangeId, 0);
        var httpResponse = await this.httpClient.PostAsJsonAsync(
                                                                 "api/authorizations/tokens",
                                                                 new UpdateTokenExchangesRequest()
                                                                 {
                                                                     Id = tokenExchangeId,
                                                                     Name = name,
                                                                     Description = description,
                                                                     ExchangeType = exchangeType,
                                                                     Enabled = enabled,
                                                                     JwksUrl = jwksUrl,
                                                                     JwtIssuer = jwtIssuer,
                                                                     JwtAudience = jwtAudience,
                                                                     JwksRetentionHours = jwksRetentionHours,
                                                                     JwtNationalIdClaimName = jwtNationalIdClaimName,
                                                                     JwtPatientNationalIdClaimName = jwtPatientNationalIdClaimName,
                                                                     JwtUiLanguageClaimName = jwtUiLanguageClaimName,
                                                                     IssuedBy = updatedBy,
                                                                     ApplicationIds = applicationIds,
                                                                     UpdateReason = updateReason,
                                                                 });
        await httpResponse.EnsureSuccessAsync();
        var response = await httpResponse.Content.ReadFromJsonAsync<GetTokenExchangesResponse>();
        if (response?.TokenExchanges == null || response.TokenExchanges.Length == 0)
        {
            throw new ResourceNotFoundException("Unable to update token exchange, no response was returned");
        }

        return response.TokenExchanges[0];
    }

    /// <inheritdoc />
    public async Task<TokenExchange?> CreateTokenExchangeAsync(string name, TokenExchangeType exchangeType, string? description = null, string? jwksUrl = null, int? jwksRetentionHours = null, string? jwtNationalIdClaimName = null, string? jwtIssuer = null, string? jwtAudience = null, string? createdBy = null, long[]? applicationIds = null, string? jwtPatientNationalIdClaimName = null, string? jwtUiLanguageClaimName = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var httpResponse = await this.httpClient.PostAsJsonAsync(
                                                                 "api/authorizations/tokens",
                                                                 new UpdateTokenExchangesRequest()
                                                                 {
                                                                     Name = name,
                                                                     Description = description,
                                                                     ExchangeType = exchangeType,
                                                                     Enabled = true,
                                                                     JwksUrl = jwksUrl,
                                                                     JwtIssuer = jwtIssuer,
                                                                     JwtAudience = jwtAudience,
                                                                     JwksRetentionHours = jwksRetentionHours,
                                                                     JwtNationalIdClaimName = jwtNationalIdClaimName,
                                                                     JwtPatientNationalIdClaimName = jwtPatientNationalIdClaimName,
                                                                     JwtUiLanguageClaimName = jwtUiLanguageClaimName,
                                                                     IssuedBy = createdBy,
                                                                     ApplicationIds = applicationIds,
                                                                 });
        await httpResponse.EnsureSuccessAsync();
        var response = await httpResponse.Content.ReadFromJsonAsync<GetTokenExchangesResponse>();
        if (response?.TokenExchanges == null || response.TokenExchanges.Length == 0)
        {
            throw new ResourceNotFoundException("Unable to create token exchange, no response was returned");
        }

        return response.TokenExchanges[0];
    }

    /// <inheritdoc />
    public async Task<bool> RefreshJwksCacheAsync(long tokenExchangeId)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(tokenExchangeId, 0);
        var httpResponse = await httpClient.PostAsJsonAsync("api/authorizations/tokens/refresh-jwks", new RefreshJwksCacheRequest { TokenExchangeId = tokenExchangeId });
        if (!httpResponse.IsSuccessStatusCode)
        {
            logger.LogWarning("Failed to refresh JWKS cache for token exchange {TokenExchangeId}, status code: {StatusCode}", tokenExchangeId, httpResponse.StatusCode);
            return false;
        }

        return true;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteTokenExchangeAsync(long tokenExchangeId)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(tokenExchangeId, 0);
        logger.LogInformation("Deleting TokenExchange {TokenExchangeId}", tokenExchangeId);
        var httpResponse = await this.httpClient.DeleteAsync($"api/authorizations/tokens/{tokenExchangeId}");
        if (httpResponse.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return false;
        }

        await httpResponse.EnsureSuccessAsync();
        return true;
    }
}
