using Directorate.Health.Authorization.Contracts.Responses.Authorization.CrossDomain;
using Directorate.Health.AuthorizationUI.Core.Providers.Interfaces.Providers;
using Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Auth.Interfaces;
using Directorate.Health.AuthorizationUI.Managers.AuthManager.Interfaces;

namespace Directorate.Health.AuthorizationUI.Managers.AuthManager;

/// <inheritdoc />
public class CrossDomainManager(
    ICrossDomainApiAccess crossDomainApiAccess,
    IAuthenticatedUserProvider authenticatedUserProvider)
    : ICrossDomainManager
{
    /// <inheritdoc />
    public async Task<CrossDomainRegistrationResponse[]> GetRegistrationsAsync()
    {
        return await crossDomainApiAccess.GetRegistrationsAsync();
    }

    /// <inheritdoc />
    public async Task<CrossDomainRegistrationResponse?> GetRegistrationAsync(long registrationId)
    {
        if (registrationId <= 0)
        {
            return null;
        }

        return await crossDomainApiAccess.GetRegistrationAsync(registrationId);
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
        string? description)
    {
        return await crossDomainApiAccess.CreateRegistrationAsync(
            tokenExchangeId,
            applicationId,
            redirectUri,
            redirectMode,
            codeTtlSeconds,
            clockSkewSeconds,
            enabled,
            description,
            authenticatedUserProvider.UserName);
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
        string? description)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(registrationId, 0);

        return await crossDomainApiAccess.UpdateRegistrationAsync(
            registrationId,
            applicationId,
            redirectUri,
            redirectMode,
            codeTtlSeconds,
            clockSkewSeconds,
            enabled,
            description,
            authenticatedUserProvider.UserName);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteRegistrationAsync(long registrationId)
    {
        if (registrationId <= 0)
        {
            return false;
        }

        return await crossDomainApiAccess.DeleteRegistrationAsync(registrationId);
    }
}
