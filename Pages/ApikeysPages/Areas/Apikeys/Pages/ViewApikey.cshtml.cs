using System.ComponentModel;
using Directorate.Health.Authorization.Contracts.Apikeys;
using Directorate.Health.Authorization.Contracts.Authorization.Applications;
using Directorate.Health.AuthorizationUI.Managers.ApikeyManager.Interfaces;
using Directorate.Health.AuthorizationUI.Managers.AuthManager.Interfaces;
using Directorate.Health.AuthorizationUI.Pages.Apikeys.Areas.Apikeys.PageModels.ViewApikey;
using Directorate.Health.AuthorizationUI.Pages.PagesShared.Enums;
using Directorate.Health.Library.AspRclExtensions.Htmx;
using Directorate.Health.Library.AspRclExtensions.Pages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;

namespace Directorate.Health.AuthorizationUI.Pages.Apikeys.Areas.Apikeys.Pages;

/// <inheritdoc />
public class ViewApikey(
    ILogger<ViewApikey> logger,
    IApikeySearchManager apikeySearchManager,
    IApikeyEditorManager apikeyEditorManager,
    IApikeyScopeManager apikeyScopeManager,
    IApikeySettingManager apikeySettingManager,
    IApplicationManager applicationManager)
    : PageModel
{
    private const string SystemIdSettingName = "system_id";

    /// <summary>
    /// The view model underpinning the screen and partials
    /// </summary>
    [Bindable(true, BindingDirection.TwoWay)]
    public ViewApikeyModel? PageModel { get; private set; }

    /// <summary>
    /// Looks up the API key that is present in the query string, failure if no key is present
    /// </summary>
    /// <param name="apikeyId"></param>
    /// <returns></returns>
    public async Task<IActionResult> OnGetAsync([FromQuery] long apikeyId)
    {
        logger.LogInformation("Get Apikey with id {ApikeyId}", apikeyId);

        var foundApikey = await apikeySearchManager.GetApikeyAsync(apikeyId);
        if (foundApikey == null)
        {
            return NotFound();
        }

        // Get the necessary apikey info to display the page only
        PageModel = new ViewApikeyModel(ModelAction.View, foundApikey);

        return Page();
    }

    /// <summary>
    /// Accepts input from the EditApikey form and updates the given API key model
    /// </summary>
    /// <param name="apikeyId"></param>
    /// <returns></returns>
    public async Task<IActionResult> OnGetEditApikeyAsync([FromQuery(Name = "ApikeyId")] long apikeyId)
    {
        var foundApikey = await apikeySearchManager.GetApikeyAsync(apikeyId);
        if (foundApikey == null)
        {
            return NotFound();
        }

        PageModel = new ViewApikeyModel(ModelAction.Edit, foundApikey);

        // Extract the current system_id value from the apikey settings
        var systemIdSetting = foundApikey.Settings?.FirstOrDefault(
            s => s.Name != null && s.Name.Equals(SystemIdSettingName, StringComparison.OrdinalIgnoreCase));
        PageModel.SystemId = systemIdSetting?.Value;

        var scopes = await apikeyScopeManager.GetScopesAsync();
        var settings = await apikeySettingManager.GetSettingsAsync();
        var applications = await applicationManager.GetApplicationsAsync();

        // Filter system_id from the general settings dropdown
        var filteredSettings = settings.Where(
            s => !s.Name!.Equals(SystemIdSettingName, StringComparison.OrdinalIgnoreCase)).ToArray();

        PageModel.AllApplications = new SelectList(applications, nameof(Application.Name), nameof(Application.Name), PageModel.SystemId);

        return Partial(Partials.Apikeys.ViewApikey.EditApikey, PageModel)
            .WithViewBag(new
                         {
                             AllScopes = new SelectList(scopes, nameof(ScopeType.Id), nameof(ScopeType.Name)),
                             AllSettings = new SelectList(filteredSettings, nameof(SettingType.Id), nameof(SettingType.Name)),
                         });
    }

    /// <summary>
    /// Initializes the page ready to create a new API key
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> OnGetCreateApikeyAsync()
    {
        var scopes = await apikeyScopeManager.GetScopesAsync();
        var settings = await apikeySettingManager.GetSettingsAsync();
        var applications = await applicationManager.GetApplicationsAsync();

        // Filter system_id from the general settings dropdown
        var filteredSettings = settings.Where(
            s => !s.Name!.Equals(SystemIdSettingName, StringComparison.OrdinalIgnoreCase)).ToArray();

        PageModel = new ViewApikeyModel(ModelAction.Create, new Apikey() { Id = 0, Value = string.Empty })
                    {
                        NewApikeyValues = new NewApikeyModel(),
                        AllScopes = new SelectList(scopes, nameof(ScopeType.Id), nameof(ScopeType.Name)),
                        AllSettings = new SelectList(filteredSettings, nameof(SettingType.Id), nameof(SettingType.Name)),
                        AllApplications = new SelectList(applications, nameof(Application.Name), nameof(Application.Name)),
                    };

        return Page();
    }

    /// <summary>
    /// Retrieves the apikey value so that it can be copied to clipboard easily
    /// </summary>
    /// <param name="apikeyId"></param>
    /// <returns></returns>
    public async Task<IActionResult> OnGetApikeyValueAsync([FromQuery] long apikeyId)
    {
        var foundApikey = await apikeySearchManager.GetApikeyAsync(apikeyId);
        if (foundApikey == null)
        {
            return NotFound();
        }

        return Content(foundApikey.Value);
    }

    /// <summary>
    /// Accepts input from the EditApikey form and updates the given API key model
    /// </summary>
    /// <param name="updatedModel"></param>
    /// <param name="apikeyScopes"></param>
    /// <param name="apikeySettings"></param>
    /// <returns></returns>
    public async Task<IActionResult> OnPutUpdateApikeyAsync(
        [FromForm] ViewApikeyModel? updatedModel,
        IEnumerable<ScopeType> apikeyScopes,
        IEnumerable<SettingInfo> apikeySettings)
    {
        Apikey? updatedApikey;

        if (updatedModel?.SelectedApikey == null)
        {
            return BadRequest();
        }

        // Validate that system_id has a value
        if (string.IsNullOrWhiteSpace(updatedModel.SystemId))
        {
            return BadRequest("A system must be selected.");
        }

        // Inject the system_id value as a setting into the settings collection
        var allSettings = await apikeySettingManager.GetSettingsAsync();
        var systemIdSettingType = allSettings.FirstOrDefault(
            s => s.Name != null && s.Name.Equals(SystemIdSettingName, StringComparison.OrdinalIgnoreCase));

        var settingsList = apikeySettings.ToList();
        if (systemIdSettingType != null)
        {
            settingsList.Add(new SettingInfo
            {
                Id = systemIdSettingType.Id,
                Name = systemIdSettingType.Name,
                Value = updatedModel.SystemId,
            });
        }

        // If creating new key, extra complexity here as when creating a new
        // key then the user enters the three first sections of the key, these
        // values are stored in a separate Model class
        if (updatedModel.Action == ModelAction.Create)
        {
            if (updatedModel.SelectedApikey is { Id: > 0 } ||
                updatedModel.NewApikeyValues == null ||
                string.IsNullOrWhiteSpace(updatedModel.NewApikeyValues.Authority) ||
                string.IsNullOrWhiteSpace(updatedModel.NewApikeyValues.Environment) ||
                string.IsNullOrWhiteSpace(updatedModel.NewApikeyValues.SystemName))
            {
                return BadRequest();
            }

            // Validate updatedModel.NewApikeyValues
            updatedApikey = await apikeyEditorManager.CreateApikeyAsync(
                                                                        updatedModel.NewApikeyValues.Authority,
                                                                        updatedModel.NewApikeyValues.Environment,
                                                                        updatedModel.NewApikeyValues.SystemName,
                                                                        updatedModel.SelectedApikey.Expires,
                                                                        updatedModel.SelectedApikey.Description,
                                                                        apikeyScopes,
                                                                        settingsList);
        }
        else
        {
            updatedApikey = await apikeyEditorManager.UpdateApikeyAsync(updatedModel.SelectedApikey, apikeyScopes, settingsList);
        }

        if (updatedApikey == null)
        {
            return NotFound("Apikey could not be found after it was modified. This is a programming error.");
        }

        PageModel = new ViewApikeyModel(ModelAction.View, updatedApikey);
        return Partial(Partials.Apikeys.ViewApikey.DisplayApikey, PageModel);
    }

    /// <summary>
    /// Permanently deletes the specified API key from the system.
    /// Requires user confirmation via SweetAlert2 before execution.
    /// </summary>
    /// <param name="apikeyId">The id of the apikey to delete</param>
    /// <returns>Redirects to the apikey list on success</returns>
    public async Task<IActionResult> OnDeleteApikeyAsync([FromQuery] long apikeyId)
    {
        logger.LogInformation("Delete Apikey with id {ApikeyId}", apikeyId);

        var foundApikey = await apikeySearchManager.GetApikeyAsync(apikeyId);
        if (foundApikey == null)
        {
            return NotFound();
        }

        if (apikeyEditorManager.IsKeyReadonly(foundApikey.Value))
        {
            return BadRequest("Cannot delete the API key that is in use by this system.");
        }

        try
        {
            await apikeyEditorManager.DeleteApikeyAsync(apikeyId);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to delete apikey with id {ApikeyId}", apikeyId);
            return StatusCode(502, "Failed to delete the API key. The backend service denied the request.");
        }

        Response.Headers["HX-Redirect"] = "/Apikeys";
        return new OkResult();
    }

    /// <summary>
    /// Adds a new template row to the list of scopes
    /// </summary>
    /// <param name="apikeyId">This value is zero if we are creating a new key, when editing this value will contain the apikey being manipulated</param>
    /// <returns></returns>
    public async Task<IActionResult> OnGetAddNewScopeToApikeyAsync(long apikeyId)
    {
        var foundApikey = new Apikey() { Id = apikeyId, Value = string.Empty };
        if (apikeyId > 0)
        {
            foundApikey = await apikeySearchManager.GetApikeyAsync(apikeyId);
            if (foundApikey == null)
            {
                return NotFound();
            }
        }

        PageModel = new ViewApikeyModel(apikeyId > 0 ? ModelAction.Edit : ModelAction.Create, foundApikey);

        var scopes = await apikeyScopeManager.GetScopesAsync();
        return Partial(Partials.Apikeys.ViewApikey.EditScopeListRow, new ScopeType() { Id = 0 })
            .WithViewBag(new
                         {
                             AllScopes = new SelectList(scopes, nameof(ScopeType.Id), nameof(ScopeType.Name)),
                         });
    }

    /// <summary>
    /// Adds a new template row to the list of settings
    /// </summary>
    /// <param name="apikeyId">This value is zero if we are creating a new key, when editing this value will contain the apikey being manipulated</param>
    /// <returns></returns>
    public async Task<IActionResult> OnGetAddNewSettingToApikeyAsync(long apikeyId)
    {
        var foundApikey = new Apikey() { Id = apikeyId, Value = string.Empty };
        if (apikeyId > 0)
        {
            foundApikey = await apikeySearchManager.GetApikeyAsync(apikeyId);
            if (foundApikey == null)
            {
                return NotFound();
            }
        }

        PageModel = new ViewApikeyModel(apikeyId > 0 ? ModelAction.Edit : ModelAction.Create, foundApikey);

        var settings = await apikeySettingManager.GetSettingsAsync();

        // Filter system_id from the general settings dropdown
        var filteredSettings = settings.Where(
            s => !s.Name!.Equals(SystemIdSettingName, StringComparison.OrdinalIgnoreCase)).ToArray();

        return Partial(Partials.Apikeys.ViewApikey.EditSettingListRow, new SettingInfo() { Id = 0 })
            .WithViewBag(new
                         {
                             AllSettings = new SelectList(filteredSettings, nameof(SettingType.Id), nameof(SettingType.Name)),
                         });
    }
}
