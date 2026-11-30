using Directorate.Health.Authorization.Contracts.Authorization.Applications;
using Directorate.Health.AuthorizationUI.Core.Providers.Interfaces.Providers;
using Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Auth.Interfaces;
using Directorate.Health.AuthorizationUI.Managers.AuthManager.Interfaces;

namespace Directorate.Health.AuthorizationUI.Managers.AuthManager;

/// <inheritdoc />
public class ApplicationManager(
    IApplicationApiAccess applicationApiAccess,
    IAuthenticatedUserProvider authenticatedUserProvider)
    : IApplicationManager
{
    /// <inheritdoc />
    public async Task<Application[]> GetApplicationsAsync()
    {
        return await applicationApiAccess.GetApplicationsAsync();
    }

    /// <inheritdoc />
    public async Task<Application?> GetApplicationAsync(long applicationId)
    {
        return await applicationApiAccess.GetApplicationAsync(applicationId);
    }

    /// <inheritdoc />
    public async Task<Application[]?> UpsertApplicationsAsync(Application[] newApps, Application[] updateApps)
    {
        // Iterate all items that were sent in and perform an update or create for them
        // Check if their name collide
        var uniqueNewApps = newApps.Where(x => !updateApps.Any(a => a.Name!.Equals(x.Name, StringComparison.OrdinalIgnoreCase)))
                                    .ToArray();

        // Write the new and changed items
        await applicationApiAccess.UpsertApplicationsAsync(uniqueNewApps, updateApps, authenticatedUserProvider.UserName);

        // Get all the rows from the database again
        return await GetApplicationsAsync();
    }
}
