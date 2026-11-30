using Directorate.Health.Authorization.Contracts.Apikeys;
using Directorate.Health.AuthorizationUI.Managers.ApikeyManager.Interfaces;
using Directorate.Health.AuthorizationUI.Pages.Apikeys.Areas.Apikeys.PageModels.Events;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Directorate.Health.AuthorizationUI.Pages.Apikeys.Areas.Apikeys.Pages;

/// <inheritdoc />
public class ViewApikeySettings(
    IApikeySettingManager settingManager)
    : PageModel
{
    /// <summary>
    /// All available settings
    /// </summary>
    public SettingType[]? Settings { get; set; }

    /// <summary>
    /// Renders the page, listing all settings available
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> OnGetAsync()
    {
        Settings = await settingManager.GetSettingsAsync();
        return Page();
    }

    /// <summary>
    /// Saves all changes made to settings by the user
    /// </summary>
    /// <param name="apikeyEditSettings">Must match the value assigned to BeginCollectionItem(apikeyEditSettings) in the cshtml</param>
    /// <param name="apikeyNewSettings">Must match the value assigned to BeginCollectionItem(apikeyNewSettings) in the cshtml</param>
    /// <returns></returns>
    public async Task<IActionResult> OnPutUpdateSettingsAsync(
        IEnumerable<SettingType> apikeyEditSettings,
        IEnumerable<SettingType> apikeyNewSettings)
    {
        var newSettings = apikeyNewSettings.Where(x => !string.IsNullOrWhiteSpace(x.Name))
                                       .ToArray();
        var editSettings = apikeyEditSettings.Where(x => !string.IsNullOrWhiteSpace(x.Name))
                                         .ToArray();

        // If any of the edit settings have the same Id return an error
        if (editSettings.DistinctBy(x => x.Name).ToArray().Length != editSettings.Length)
        {
            return BadRequest("Duplicate setting names in request");
        }

        // Iterate all settings that were sent in and perform an update or create for them
        // Check if their name collide
        var uniqueNewSettings = newSettings.Where(x => !editSettings.Any(a => a.Name!.Equals(x.Name, StringComparison.OrdinalIgnoreCase)))
                                       .ToArray();

        // Perform a single action update for all values
        Settings = await settingManager.UpdateAndCreateSettingsAsync(editSettings, uniqueNewSettings);
        return Partial(Partials.Apikeys.ViewApikeySettings.ApikeySettingsList, this);
    }

    /// <summary>
    /// Displays a new editable setting form to allow for inline saving of a new one
    /// </summary>
    /// <returns></returns>
    public Task<IActionResult> OnGetCreateSettingAsync()
    {
        // Trigger the edit event for the page to show the save buttons
        Response.Headers["HX-Trigger-After-Swap"] = HxTriggerAfterSwapEvents.ViewApikeySettings.EnterEditMode;
        return Task.FromResult<IActionResult>(Partial(Partials.Apikeys.ViewApikeySettings.EditApikeySettingsListRow, new SettingType() { Id = null, Enabled = true }));
    }

    /// <summary>
    /// Sets an already existing Setting into edit mode
    /// </summary>
    /// <param name="settingId"></param>
    /// <returns></returns>
    public async Task<IActionResult> OnGetEditSettingsAsync([FromQuery]long settingId)
    {
        // Trigger the edit event for the page to show the save buttons
        Response.Headers["HX-Trigger-After-Swap"] = HxTriggerAfterSwapEvents.ViewApikeySettings.EnterEditMode;
        return await CoreDisplaySettingsAsync(settingId, Partials.Apikeys.ViewApikeySettings.EditApikeySettingsListRow);
    }

    /// <summary>
    /// Sets an already existing Setting into edit mode
    /// </summary>
    /// <param name="settingId"></param>
    /// <returns></returns>
    public async Task<IActionResult> OnGetDisplaySettingsAsync([FromQuery]long settingId)
    {
        return await CoreDisplaySettingsAsync(settingId, Partials.Apikeys.ViewApikeySettings.DisplayApikeySettingsListRow);
    }

    private async Task<IActionResult> CoreDisplaySettingsAsync(long settingId, string partialViewName)
    {
        if (settingId < 1)
        {
            return NotFound();
        }

        var foundSettingType = await settingManager.GetSettingAsync(settingId);
        if (foundSettingType == null)
        {
            return NotFound();
        }

        return Partial(partialViewName, foundSettingType);
    }
}
