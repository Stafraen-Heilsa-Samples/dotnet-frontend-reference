using System.ComponentModel;
using Directorate.Health.Authorization.Contracts.Authorization.Applications;
using Directorate.Health.AuthorizationUI.Managers.AuthManager.Interfaces;
using Directorate.Health.AuthorizationUI.Pages.Authorization.Areas.Authorization.PageModels.Events;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Directorate.Health.AuthorizationUI.Pages.Authorization.Areas.Authorization.Pages;

/// <inheritdoc />
public class Applications(
    IApplicationManager applicationManager)
    : PageModel
{
    /// <summary>
    /// All applications available
    /// </summary>
    [Bindable(BindableSupport.Yes, BindingDirection.TwoWay)]
    public Application[]? ApplicationsList { get; set; }

    /// <summary>
    /// Renders the page, listing all applications available
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> OnGetAsync()
    {
        ApplicationsList = await applicationManager.GetApplicationsAsync();
        return Page();
    }

    /// <summary>
    /// Saves all changes to the applications and replaces the applications table
    /// </summary>
    /// <param name="editApplications"></param>
    /// <param name="newApplications"></param>
    /// <returns></returns>
    public async Task<IActionResult> OnPutUpdateApplicationsAsync(
        IEnumerable<Application> editApplications,
        IEnumerable<Application> newApplications)
    {
        var cleanNewApplications = newApplications.Where(x => !string.IsNullOrWhiteSpace(x.Name)).ToArray();
        var cleanEditApplications = editApplications.Where(x => !string.IsNullOrWhiteSpace(x.Name)).ToArray();

        // If any of the incoming values have the same name return an error
        if (cleanEditApplications.DistinctBy(x => x.Name).ToArray().Length != cleanEditApplications.Length)
        {
            return BadRequest("Duplicate scope names, please ensure that all scopes have unique names");
        }

        // Perform a single action update for all values
        ApplicationsList = await applicationManager.UpsertApplicationsAsync(cleanNewApplications, cleanEditApplications);
        return Partial(Partials.Authorization.Applications.ApplicationsList, this);
    }

    /// <summary>
    /// Returns a new Application row in editmode
    /// </summary>
    /// <returns></returns>
    public Task<IActionResult> OnGetCreateApplicationAsync()
    {
        // Trigger the edit event for the page to show the save buttons
        Response.Headers["HX-Trigger-After-Swap"] = HxTriggerAfterSwapEvents.ApplicationsList.EnterEditMode;
        return Task.FromResult<IActionResult>(Partial(Partials.Authorization.Applications.EditApplicationsListRow, new Application() { Id = 0, Enabled = true }));
    }

    /// <summary>
    /// Sets an already existing Application into edit mode
    /// </summary>
    /// <param name="applicationId"></param>
    /// <returns></returns>
    public async Task<IActionResult> OnGetEditApplicationsAsync([FromQuery]long applicationId)
    {
        // Trigger the edit event for the page to show the save buttons
        Response.Headers["HX-Trigger-After-Swap"] = HxTriggerAfterSwapEvents.ApplicationsList.EnterEditMode;
        return await CoreDisplayApplicationAsync(applicationId, Partials.Authorization.Applications.EditApplicationsListRow);
    }

    /// <summary>
    /// Sets an already existing Scope into view mode
    /// </summary>
    /// <param name="applicationId"></param>
    /// <returns></returns>
    public async Task<IActionResult> OnGetDisplayApplicationAsync([FromQuery]long applicationId)
    {
        return await CoreDisplayApplicationAsync(applicationId, Partials.Authorization.Applications.DisplayApplicationsListRow);
    }

    private async Task<IActionResult> CoreDisplayApplicationAsync(long applicationId, string partialViewName)
    {
        if (applicationId < 1)
        {
            return NotFound();
        }

        var foundApplication = await applicationManager.GetApplicationAsync(applicationId);
        if (foundApplication == null)
        {
            return NotFound();
        }

        return Partial(partialViewName, foundApplication);
    }
}
