using Directorate.Health.Authorization.Contracts.Authorization.Tokens;
using Directorate.Health.AuthorizationUI.Core.Configuration.Exceptions;
using Directorate.Health.AuthorizationUI.Core.Providers.Interfaces.Providers;
using Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Auth.Interfaces;
using Directorate.Health.AuthorizationUI.Managers.AuthManager.Interfaces;

namespace Directorate.Health.AuthorizationUI.Managers.AuthManager;

/// <inheritdoc />
public class TokenExchangeManager(
    ITokenExchangeApiAccess tokenExchangeApiAccess,
    IAuthenticatedUserProvider authenticatedUserProvider)
    : ITokenExchangeManager
{
    /// <inheritdoc />
    public async Task<TokenExchange[]> GetTokenExchangesAsync()
    {
        return await tokenExchangeApiAccess.GetTokenExchangesAsync();
    }

    /// <inheritdoc />
    public async Task<TokenExchange?> UpdateTokenExchangeEnabledStateAsync(long tokenExchangeId, bool enabled)
    {
        if (tokenExchangeId <= 0)
        {
            return null;
        }

        return await tokenExchangeApiAccess.UpdateTokenExchangeAsync(tokenExchangeId,
                                                                     enabled: enabled,
                                                                     updatedBy: authenticatedUserProvider.UserName);
    }

    /// <inheritdoc />
    public async Task<TokenExchange?> GetTokenExchangeAsync(long tokenExchangeId)
    {
        if (tokenExchangeId <= 0)
        {
            return null;
        }

        return await tokenExchangeApiAccess.GetTokenExchangeAsync(tokenExchangeId);
    }

    /// <inheritdoc />
    public async Task<TokenExchange?> CreateTokenExchangeAsync(string name, string? description, TokenExchangeType exchangeType, string? jwksUrl, string? jwtIssuer, string? jwtAudience, int? jwksRetentionHours, string? jwtNationalIdClaimName, long[]? applicationIds, string? jwtPatientNationalIdClaimName = null, string? jwtUiLanguageClaimName = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        return await tokenExchangeApiAccess.CreateTokenExchangeAsync(name, exchangeType, description, jwksUrl, jwksRetentionHours, jwtNationalIdClaimName, jwtIssuer, jwtAudience, authenticatedUserProvider.UserName, applicationIds ?? [], jwtPatientNationalIdClaimName, jwtUiLanguageClaimName);
    }

    /// <inheritdoc />
    public async Task<TokenExchange?> UpdateTokenExchangeAsync(long exchangeId, string? name, string? description, TokenExchangeType? exchangeType, bool? enabled, string? jwksUrl, string? jwtIssuer, string? jwtAudience, int? jwksRetentionHours, string? jwtNationalIdClaimName, long[]? applicationIds, string? jwtPatientNationalIdClaimName = null, string? jwtUiLanguageClaimName = null)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(exchangeId, 0);

        return await tokenExchangeApiAccess.UpdateTokenExchangeAsync(exchangeId, name, description, exchangeType, jwksUrl, jwksRetentionHours, jwtNationalIdClaimName, jwtIssuer, jwtAudience, enabled, authenticatedUserProvider.UserName, null, applicationIds ?? [], jwtPatientNationalIdClaimName, jwtUiLanguageClaimName);
    }

    /// <inheritdoc />
    public async Task<bool> RefreshJwksCacheAsync(long tokenExchangeId)
    {
        if (tokenExchangeId <= 0)
        {
            return false;
        }

        return await tokenExchangeApiAccess.RefreshJwksCacheAsync(tokenExchangeId);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteTokenExchangeAsync(long tokenExchangeId)
    {
        if (tokenExchangeId <= 0)
        {
            return false;
        }

        return await tokenExchangeApiAccess.DeleteTokenExchangeAsync(tokenExchangeId);
    }
}
