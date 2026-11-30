using System.ComponentModel;
using Directorate.Health.Authorization.Contracts.Authorization.Institutions;
using Directorate.Health.AuthorizationUI.Managers.AuthManager.Interfaces;
using Directorate.Health.AuthorizationUI.Pages.Authorization.Areas.Authorization.PageModels.Events;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Directorate.Health.AuthorizationUI.Pages.Authorization.Areas.Authorization.Pages;

/// <inheritdoc />
public class Institutions(
    IInstitutionManager institutionManager)
    : PageModel
{
    /// <summary>
    /// All institutions available
    /// </summary>
    [Bindable(BindableSupport.Yes, BindingDirection.TwoWay)]
    public Institution[]? InstitutionsList { get; set; }

    /// <summary>
    /// Renders the page, listing all institutions available
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> OnGetAsync()
    {
        InstitutionsList = await institutionManager.GetInstitutionsAsync();
        return Page();
    }

    /// <summary>
    /// Saves all changes to the institutions and replaces the institutions table
    /// </summary>
    /// <param name="editInstitutions"></param>
    /// <param name="newInstitutions"></param>
    /// <returns></returns>
    public async Task<IActionResult> OnPutUpdateInstitutionsAsync(
        IEnumerable<Institution> editInstitutions,
        IEnumerable<Institution> newInstitutions)
    {
        var cleanNewInstitutions = newInstitutions.Where(x => !string.IsNullOrWhiteSpace(x.Name)).ToArray();
        var cleanEditInstitutions = editInstitutions.Where(x => !string.IsNullOrWhiteSpace(x.Name)).ToArray();

        // If any of the incoming values have the same name return an error
        if (cleanEditInstitutions.DistinctBy(x => x.Name).ToArray().Length != cleanEditInstitutions.Length)
        {
            return BadRequest("Duplicate scope names, please ensure that all scopes have unique names");
        }

        // Perform a single action update for all values
        InstitutionsList = await institutionManager.UpsertInstitutionsAsync(cleanNewInstitutions, cleanEditInstitutions);
        return Partial(Partials.Authorization.Institutions.InstitutionsList, this);
    }

    /// <summary>
    /// Returns a new Institution row in editmode
    /// </summary>
    /// <returns></returns>
    public Task<IActionResult> OnGetCreateInstitutionAsync()
    {
        // Trigger the edit event for the page to show the save buttons
        Response.Headers["HX-Trigger-After-Swap"] = HxTriggerAfterSwapEvents.Institutions.EnterEditMode;
        return Task.FromResult<IActionResult>(Partial(Partials.Authorization.Institutions.EditInstitutionsListRow, new Institution() { Id = 0, Enabled = true }));
    }

    /// <summary>
    /// Sets an already existing Institution into edit mode
    /// </summary>
    /// <param name="institutionId"></param>
    /// <returns></returns>
    public async Task<IActionResult> OnGetEditInstitutionsAsync([FromQuery]long institutionId)
    {
        // Trigger the edit event for the page to show the save buttons
        Response.Headers["HX-Trigger-After-Swap"] = HxTriggerAfterSwapEvents.Institutions.EnterEditMode;
        return await CoreDisplayInstitutionAsync(institutionId, Partials.Authorization.Institutions.EditInstitutionsListRow);
    }

    /// <summary>
    /// Sets an already existing Scope into view mode
    /// </summary>
    /// <param name="institutionId"></param>
    /// <returns></returns>
    public async Task<IActionResult> OnGetDisplayInstitutionAsync([FromQuery]long institutionId)
    {
        return await CoreDisplayInstitutionAsync(institutionId, Partials.Authorization.Institutions.DisplayInstitutionsListRow);
    }

    private async Task<IActionResult> CoreDisplayInstitutionAsync(long institutionId, string partialViewName)
    {
        if (institutionId < 1)
        {
            return NotFound();
        }

        var foundInstitution = await institutionManager.GetInstitutionAsync(institutionId);
        if (foundInstitution == null)
        {
            return NotFound();
        }

        return Partial(partialViewName, foundInstitution);
    }
}
