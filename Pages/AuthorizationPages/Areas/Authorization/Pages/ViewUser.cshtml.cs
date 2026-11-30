using System.ComponentModel;
using Directorate.Health.Authorization.Contracts.Authorization.Applications;
using Directorate.Health.Authorization.Contracts.Authorization.Institutions;
using Directorate.Health.Authorization.Contracts.Authorization.Roles;
using Directorate.Health.Authorization.Contracts.Authorization.Users;
using Directorate.Health.AuthorizationUI.Managers.AuthManager.Interfaces;
using Directorate.Health.AuthorizationUI.Pages.Authorization.Areas.Authorization.PageModels.Users;
using Directorate.Health.AuthorizationUI.Pages.PagesShared.Enums;
using Directorate.Health.Library.AspRclExtensions.Pages;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;

namespace Directorate.Health.AuthorizationUI.Pages.Authorization.Areas.Authorization.Pages;

/// <summary>
/// Represents the Razor PageModel responsible for viewing, creating, editing,
/// and updating authorization users.
/// This page coordinates loading of existing users, initialization of new user creation,
/// and generation of HTMX-driven partials for editing or displaying user details.
/// </summary>
/// <param name="logger">The logging abstraction used for operational diagnostics.</param>
/// <param name="userManager">Service abstraction responsible for retrieving, creating, and updating users.</param>
/// <param name="roleManager">Service abstraction for retrieving available authorization roles.</param>
/// <param name="applicationManager">Service abstraction for retrieving available applications used for authorization assignment.</param>
/// <param name="institutionManager">Service abstraction for retrieving institution data including entries representing “All”.</param>
/// <inheritdoc />
public class ViewUser(
    ILogger<ViewUser> logger,
    IUserManager userManager,
    IRoleManager roleManager,
    IApplicationManager applicationManager,
    IInstitutionManager institutionManager)
    : PageModel
{
    /// <summary>
    /// Gets the view model that represents the user currently being viewed, edited,
    /// or created.
    /// Bound two-way to support HTMX-driven partial updates.
    /// </summary>
    [Bindable(true, BindingDirection.TwoWay)]
    public SelectedUserModel? PageModel { get; private set; }

    /// <summary>
    /// Handles initial page load for viewing a specific user.
    /// Loads the user by identifier and returns the full Razor page.
    /// If the user cannot be found, returns <see cref="NotFoundResult"/>.
    /// </summary>
    /// <param name="userId">The identifier of the user to view.</param>
    /// <returns>
    /// A <see cref="PageResult"/> when the user exists; otherwise <see cref="NotFoundResult"/>.
    /// </returns>
    public async Task<IActionResult> OnGetAsync([FromQuery] long userId)
    {
        logger.LogInformation("Get user with id {UserId}", userId);

        var foundUser = await userManager.GetUserAsync(userId);
        if (foundUser == null)
        {
            return NotFound();
        }

        // Get the necessary apikey info to display the page only
        PageModel = new SelectedUserModel(ModelAction.View, foundUser);

        return Page();
    }

    /// <summary>
    /// Initializes a new-user creation view by loading roles, applications, and institutions
    /// and returning the Razor page with a creation-mode view model.
    /// </summary>
    /// <returns>A <see cref="PageResult"/> containing the create-user model.</returns>
    public async Task<IActionResult> OnGetCreateUserAsync()
    {
        var roles = await roleManager.GetRolesAsync();
        var apps = await applicationManager.GetApplicationsAsync();
        var institutions = await institutionManager.GetInstitutionsWithAllEntryAsync();
        PageModel = new SelectedUserModel(ModelAction.Create, new User() { Id = 0, Enabled = true })
                    {
                        AllRoles = new SelectList(roles, nameof(Role.Id), nameof(Role.Name)),
                        AllApplications = new SelectList(apps, nameof(Application.Id), nameof(Application.Name)),
                        AllInstitutions = new SelectList(institutions, nameof(Institution.Id), nameof(Institution.Name)),
                    };

        return Page();
    }

    /// <summary>
    /// Produces an HTMX partial view containing the editing interface for a specific user.
    /// Returns <see cref="NotFoundResult"/> if the target user does not exist.
    /// </summary>
    /// <param name="userId">The identifier of the user to edit.</param>
    /// <returns>
    /// A partial view representing the user editor, or <see cref="NotFoundResult"/>
    /// if the user cannot be located.
    /// </returns>
    public async Task<IActionResult> OnGetEditUserAsync([FromQuery(Name = "UserId")] long userId)
    {
        var user = await userManager.GetUserAsync(userId);
        if (user == null)
        {
            return NotFound();
        }

        var roles = await roleManager.GetRolesAsync();
        var apps = await applicationManager.GetApplicationsAsync();
        var institutions = await institutionManager.GetInstitutionsWithAllEntryAsync();
        var model = new SelectedUserModel(ModelAction.Edit, user)
                    {
                        AllRoles = new SelectList(roles, nameof(Role.Id), nameof(Role.Name)),
                        AllApplications = new SelectList(apps, nameof(Application.Id), nameof(Application.Name)),
                        AllInstitutions = new SelectList(institutions, nameof(Institution.Id), nameof(Institution.Name)),
                    };

        return Partial(Partials.Authorization.ViewUser.EditUser, model);
    }

    /// <summary>
    /// Handles HTMX PUT operations from the edit-user partial.
    /// Creates a new user when in create mode or updates an existing user otherwise.
    /// Validates essential fields for new-user creation.
    /// Returns a display-mode partial of the updated user, or appropriate error results.
    /// </summary>
    /// <param name="updatedModel">The form-bound user model submitted by the client.</param>
    /// <param name="userRoles">The role assignments to apply to the user.</param>
    /// <returns>
    /// A partial view of the updated or newly created user;
    /// <see cref="BadRequestResult"/> for invalid input;
    /// <see cref="NotFoundResult"/> if the user cannot be found after update.
    /// </returns>
    public async Task<IActionResult> OnPutUpdateUserAsync(
        [FromForm] SelectedUserModel? updatedModel,
        IEnumerable<UserRole> userRoles)
    {
        User? updatedUser;

        if (updatedModel == null)
        {
            return BadRequest();
        }

        // If creating a new user
        var userToUpdate = updatedModel.SelectedUser;
        if (updatedModel.Action == ModelAction.Create)
        {
            if (userToUpdate.Id > 0 ||
                string.IsNullOrWhiteSpace(userToUpdate.NationalId) ||
                string.IsNullOrWhiteSpace(userToUpdate.FullName))
            {
                return BadRequest();
            }

            updatedUser = await userManager.CreateUserAsync(userToUpdate.NationalId,
                                                            userToUpdate.FullName,
                                                            userToUpdate.Email,
                                                            enabledState: true,
                                                            userRoles.ToArray());
        }
        else
        {
            updatedUser = await userManager.UpdateUserAsync(userToUpdate, userRoles.ToArray());
        }

        if (updatedUser == null)
        {
            return NotFound("User could not be found after it was modified. This is a system error.");
        }

        PageModel = new SelectedUserModel(ModelAction.View, updatedUser);
        return Partial(Partials.Authorization.ViewUser.DisplayUser, PageModel);
    }

    /// <summary>
    /// Permanently deletes the specified user from the system.
    /// Requires user confirmation via HTMX hx-confirm before execution.
    /// </summary>
    /// <param name="userId">The id of the user to delete.</param>
    /// <returns>Redirects to the user list on success.</returns>
    public async Task<IActionResult> OnDeleteUserAsync([FromQuery] long userId)
    {
        logger.LogInformation("Delete User with id {UserId}", userId);

        var foundUser = await userManager.GetUserAsync(userId);
        if (foundUser == null)
        {
            return NotFound();
        }

        try
        {
            await userManager.DeleteUserAsync(userId);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to delete user with id {UserId}", userId);
            return StatusCode(StatusCodes.Status502BadGateway, "Failed to delete the user. The backend service denied the request.");
        }

        Response.Headers["HX-Redirect"] = "/Authorization";
        return new OkResult();
    }

    /// <summary>
    /// Generates an HTMX partial representing a new, blank role-row in edit mode.
    /// Used to dynamically insert additional role entries during user editing.
    /// If <paramref name="userId"/> references an existing user, that user is retrieved;
    /// otherwise, a placeholder user definition is used.
    /// </summary>
    /// <param name="userId">The identifier of the user to whom the new role row will apply.</param>
    /// <returns>
    /// A partial view representing a new role-row, including necessary lookup data.
    /// Returns <see cref="NotFoundResult"/> if the referenced user does not exist.
    /// </returns>
    public async Task<IActionResult> OnGetAddNewRoleToUserAsync(long userId)
    {
        // If we are creating a new one then just create a placeholder userobject
        var foundUser = new User() { Id = userId };
        if (userId > 0)
        {
            foundUser = await userManager.GetUserAsync(userId);
            if (foundUser == null)
            {
                return NotFound();
            }
        }

        var roles = await roleManager.GetRolesAsync();
        var apps = await applicationManager.GetApplicationsAsync();
        var institutions = await institutionManager.GetInstitutionsWithAllEntryAsync();
        return Partial(Partials.Authorization.ViewUser.EditUserRolesListRow, new UserRole { UserId = foundUser.Id, Enabled = true })
            .WithViewBag(new
                         {
                             IsNewRow = true,
                             AllRoles = new SelectList(roles, nameof(Role.Id), nameof(Role.Name)),
                             AllApplications = new SelectList(apps, nameof(Application.Id), nameof(Application.Name)),
                             AllInstitutions = new SelectList(institutions, nameof(Institution.Id), nameof(Institution.Name)),
                         });
    }
}
