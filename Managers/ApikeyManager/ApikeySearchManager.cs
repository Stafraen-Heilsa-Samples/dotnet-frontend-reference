using Directorate.Health.Authorization.Contracts.Apikeys;
using Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Apikeys.Interfaces;
using Directorate.Health.AuthorizationUI.Managers.ApikeyManager.Interfaces;
using Microsoft.Extensions.Logging;

namespace Directorate.Health.AuthorizationUI.Managers.ApikeyManager;

/// <inheritdoc />
public class ApikeySearchManager(
    ILogger<ApikeySearchManager> logger,
    IApikeyApiAccess apikeyApiAccess)
    : IApikeySearchManager
{
    /// <inheritdoc />
    public async Task<Apikey[]> GetApikeysAsync()
    {
        logger.LogInformation("Getting apikeys");
        return await apikeyApiAccess.GetApikeysAsync();
    }

    /// <inheritdoc />
    public async Task<Apikey[]> SearchApikeysAsync(string? searchQuery)
    {
        logger.LogInformation("Searching all apikeys using query {SearchQuery}", searchQuery);
        return await apikeyApiAccess.SearchApikeysAsync(searchQuery);
    }

    /// <inheritdoc />
    public async Task<Apikey?> GetApikeyAsync(long apikeyId)
    {
        return await apikeyApiAccess.GetApikeyAsync(apikeyId);
    }
}
