using System.ComponentModel;
using Directorate.Health.Authorization.Contracts.Authorization.Users;
using Directorate.Health.AuthorizationUI.Managers.AuthManager.Interfaces;
using Directorate.Health.AuthorizationUI.Pages.Authorization.Areas.Authorization.PageModels.Users;
using Directorate.Health.AuthorizationUI.Pages.PagesShared.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace Directorate.Health.AuthorizationUI.Pages.Authorization.Areas.Authorization.Pages;

/// <inheritdoc />
public class Users(
    ILogger<Users> logger,
    IUserManager userManager)
    : PageModel
{
    /// <summary>
    /// Gets or sets the list of users to display on the page
    /// </summary>
    [Bindable(BindableSupport.Yes, BindingDirection.TwoWay)]
    public User[]? UserList { get; set; }

    /// <summary>
    /// Gets or sets optional search parameter, query, that will be applied to the apikeys that are returned
    /// </summary>
    [BindProperty(Name = "query")]
    public string SearchQuery { get; set; } = string.Empty;

    /// <summary>
    /// Initializes the page
    /// </summary>
    /// <returns>the page</returns>
    public async Task<IActionResult> OnGetAsync()
    {
        UserList = await userManager.GetUsersAsync();
        return Page();
    }

    /// <summary>
    /// Executes a search and returns the search results and the partial for the results table
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> OnPostSearchAsync()
    {
        UserList = await userManager.SearchUsersAsync(SearchQuery);
        logger.LogInformation("Loading {PageName} search results for Query '{SearchQuery}' with {ResultsCount} user results", "Users", SearchQuery, UserList?.Length);
        return Partial(Partials.Authorization.Users.UsersList, this);
    }

    /// <summary>
    /// Disables the current user
    /// </summary>
    /// <param name="userId"></param>
    /// <returns></returns>
    public async Task<IActionResult> OnPatchDisableUserAsync(long? userId)
    {
        if (userId is not > 0)
        {
            return NotFound();
        }

        var user = await userManager.UpdateUserEnabledStateAsync(userId.Value, enabled: false);
        return Partial(Partials.Authorization.Users.UsersListRow, user);
    }

    /// <summary>
    /// Enables the current user
    /// </summary>
    /// <param name="userId"></param>
    /// <returns></returns>
    public async Task<IActionResult> OnPatchReEnableUserAsync(long? userId)
    {
        if (userId is not > 0)
        {
            return NotFound();
        }

        var user = await userManager.UpdateUserEnabledStateAsync(userId.Value, enabled: true);
        return Partial(Partials.Authorization.Users.UsersListRow, user);
    }
}
