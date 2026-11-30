using Directorate.Health.Authorization.Contracts.Authorization.Institutions;
using Directorate.Health.AuthorizationUI.Core.Providers.Interfaces.Providers;
using Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Auth.Interfaces;
using Directorate.Health.AuthorizationUI.Managers.AuthManager.Interfaces;

namespace Directorate.Health.AuthorizationUI.Managers.AuthManager;

/// <inheritdoc />
public class InstitutionManager(
    IInstitutionApiAccess institutionApiAccess,
    IAuthenticatedUserProvider authenticatedUserProvider)
    : IInstitutionManager
{
    /// <inheritdoc />
    public async Task<Institution[]> GetInstitutionsAsync()
    {
        return await institutionApiAccess.GetInstitutionsAsync();
    }

    /// <inheritdoc />
    public async Task<Institution[]> GetInstitutionsWithAllEntryAsync()
    {
        var institutions = await GetInstitutionsAsync();

        // Add the special "all" institutions entry
        return new Institution[1] { new() { Id = 0, Name = "*" } }.Concat(institutions).ToArray();
    }

    /// <inheritdoc />
    public async Task<Institution?> GetInstitutionAsync(long institutionId)
    {
        return await institutionApiAccess.GetInstitutionAsync(institutionId);
    }

    /// <inheritdoc />
    public async Task<Institution[]?> UpsertInstitutionsAsync(Institution[] newInstitutions, Institution[] updateInstitutions)
    {
        // Iterate all items that were sent in and perform an update or create for them
        // Check if their name collide
        var uniqueNewInst = newInstitutions.Where(x => !updateInstitutions.Any(a => a.Name!.Equals(x.Name, StringComparison.OrdinalIgnoreCase)))
                                           .ToArray();

        // Write the new and changed items
        await institutionApiAccess.UpsertInstitutionsAsync(uniqueNewInst, updateInstitutions, authenticatedUserProvider.UserName);

        // Get all the rows from the database again
        return await GetInstitutionsAsync();
    }
}
