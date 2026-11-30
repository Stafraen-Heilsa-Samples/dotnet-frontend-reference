using System.ComponentModel;
using Directorate.Health.Authorization.Contracts.Authorization.Roles;
using Directorate.Health.AuthorizationUI.Managers.AuthManager.Interfaces;
using Directorate.Health.AuthorizationUI.Pages.Authorization.Areas.Authorization.PageModels.Events;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Directorate.Health.AuthorizationUI.Pages.Authorization.Areas.Authorization.Pages;

/// <inheritdoc />
public class Roles(
    IRoleManager roleManager)
    : PageModel
{
    /// <summary>
    /// All roles available
    /// </summary>
    [Bindable(BindableSupport.Yes, BindingDirection.TwoWay)]
    public Role[]? RolesList { get; set; }

    /// <summary>
    /// Renders the page, listing all roles available
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> OnGetAsync()
    {
        RolesList = await roleManager.GetRolesAsync();
        return Page();
    }

    /// <summary>
    /// Saves all changes to the roles and replaces the roles table
    /// </summary>
    /// <param name="editRoles"></param>
    /// <param name="newRoles"></param>
    /// <returns></returns>
    public async Task<IActionResult> OnPutUpdateRolesAsync(
        IEnumerable<Role> editRoles,
        IEnumerable<Role> newRoles)
    {
        var cleanNewRoles = newRoles.Where(x => !string.IsNullOrWhiteSpace(x.Name)).ToArray();
        var cleanEditRoles = editRoles.Where(x => !string.IsNullOrWhiteSpace(x.Name)).ToArray();

        // If any of the incoming values have the same name return an error
        if (cleanEditRoles.DistinctBy(x => x.Name).ToArray().Length != cleanEditRoles.Length)
        {
            return BadRequest("Duplicate scope names, please ensure that all scopes have unique names");
        }

        // Perform a single action update for all values
        RolesList = await roleManager.UpsertRolesAsync(cleanNewRoles, cleanEditRoles);
        return Partial(Partials.Authorization.Roles.RolesList, this);
    }

    /// <summary>
    /// Returns a new Role row in editmode
    /// </summary>
    /// <returns></returns>
    public Task<IActionResult> OnGetCreateRoleAsync()
    {
        // Trigger the edit event for the page to show the save buttons
        Response.Headers["HX-Trigger-After-Swap"] = HxTriggerAfterSwapEvents.RolesList.EnterEditMode;
        return Task.FromResult<IActionResult>(Partial(Partials.Authorization.Roles.EditRolesListRow, new Role() { Id = 0, Enabled = true }));
    }

    /// <summary>
    /// Sets an already existing Role into edit mode
    /// </summary>
    /// <param name="roleId"></param>
    /// <returns></returns>
    public async Task<IActionResult> OnGetEditRolesAsync([FromQuery]long roleId)
    {
        // Trigger the edit event for the page to show the save buttons
        Response.Headers["HX-Trigger-After-Swap"] = HxTriggerAfterSwapEvents.RolesList.EnterEditMode;
        return await CoreDisplayRoleAsync(roleId, Partials.Authorization.Roles.EditRolesListRow);
    }

    /// <summary>
    /// Sets an already existing Scope into view mode
    /// </summary>
    /// <param name="roleId"></param>
    /// <returns></returns>
    public async Task<IActionResult> OnGetDisplayRoleAsync([FromQuery]long roleId)
    {
        return await CoreDisplayRoleAsync(roleId, Partials.Authorization.Roles.DisplayRolesListRow);
    }

    private async Task<IActionResult> CoreDisplayRoleAsync(long roleId, string partialViewName)
    {
        if (roleId < 1)
        {
            return NotFound();
        }

        var foundRole = await roleManager.GetRoleAsync(roleId);
        if (foundRole == null)
        {
            return NotFound();
        }

        return Partial(partialViewName, foundRole);
    }
}
