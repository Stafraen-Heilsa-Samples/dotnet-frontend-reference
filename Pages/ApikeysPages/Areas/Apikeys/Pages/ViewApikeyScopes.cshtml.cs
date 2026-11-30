using Directorate.Health.Authorization.Contracts.Apikeys;
using Directorate.Health.AuthorizationUI.Managers.ApikeyManager.Interfaces;
using Directorate.Health.AuthorizationUI.Pages.Apikeys.Areas.Apikeys.PageModels.Events;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace Directorate.Health.AuthorizationUI.Pages.Apikeys.Areas.Apikeys.Pages;

/// <inheritdoc />
public class ViewApikeyScopes(
    IApikeyScopeManager apikeyScopeManager)
    : PageModel
{
    /// <summary>
    /// All scopes available
    /// </summary>
    public ScopeType[]? Scopes { get; set; }

    /// <summary>
    /// Renders the page, listing all scopes available
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> OnGetAsync()
    {
        Scopes = await apikeyScopeManager.GetScopesAsync();
        return Page();
    }

    /// <summary>
    /// Saves all changes made to scopes by the user
    /// </summary>
    /// <param name="apikeyEditScopes"></param>
    /// <param name="apikeyNewScopes"></param>
    /// <returns></returns>
    public async Task<IActionResult> OnPutUpdateScopesAsync(
        IEnumerable<ScopeType> apikeyEditScopes,
        IEnumerable<ScopeType> apikeyNewScopes)
    {
        var newScopes = apikeyNewScopes.Where(x => !string.IsNullOrWhiteSpace(x.Name)).ToArray();
        var editScopes = apikeyEditScopes.Where(x => !string.IsNullOrWhiteSpace(x.Name)).ToArray();

        // If any of the editScopes have the same name return an error
        if (editScopes.DistinctBy(x => x.Name).ToArray().Length != editScopes.Length)
        {
            return BadRequest("Duplicate scope names in request");
        }

        // Perform a single action update for all values
        Scopes = await apikeyScopeManager.UpsertScopesAsync(editScopes, newScopes);
        return Partial(Partials.Apikeys.ViewApikeyScopes.ApikeyScopesList, this);
    }

    /// <summary>
    /// Displays a new editable scope form to allow for inline saving of a new one
    /// </summary>
    /// <returns></returns>
    public Task<IActionResult> OnGetCreateScopeAsync()
    {
        // Trigger the edit event for the page to show the save buttons
        Response.Headers["HX-Trigger-After-Swap"] = HxTriggerAfterSwapEvents.ViewApikeyScopes.EnterEditMode;
        return Task.FromResult<IActionResult>(Partial(Partials.Apikeys.ViewApikeyScopes.EditApikeyScopesListRow, new ScopeType() { Id = 0, Enabled = true }));
    }

    /// <summary>
    /// Sets an already existing Scope into edit mode
    /// </summary>
    /// <param name="scopeId"></param>
    /// <returns></returns>
    public async Task<IActionResult> OnGetEditScopeAsync([FromQuery]long scopeId)
    {
        // Trigger the edit event for the page to show the save buttons
        Response.Headers["HX-Trigger-After-Swap"] = HxTriggerAfterSwapEvents.ViewApikeyScopes.EnterEditMode;
        return await CoreDisplayScopeAsync(scopeId, Partials.Apikeys.ViewApikeyScopes.EditApikeyScopesListRow);
    }

    /// <summary>
    /// Sets an already existing Scope into view mode
    /// </summary>
    /// <param name="scopeId"></param>
    /// <returns></returns>
    public async Task<IActionResult> OnGetDisplayScopeAsync([FromQuery]long scopeId)
    {
        return await CoreDisplayScopeAsync(scopeId, Partials.Apikeys.ViewApikeyScopes.DisplayApikeyScopesListRow);
    }

    private async Task<IActionResult> CoreDisplayScopeAsync(long scopeId, string partialViewName)
    {
        if (scopeId < 1)
        {
            return NotFound();
        }

        var foundScopeType = await apikeyScopeManager.GetScopeAsync(scopeId);
        if (foundScopeType == null)
        {
            return NotFound();
        }

        return Partial(partialViewName, foundScopeType);
    }
}
