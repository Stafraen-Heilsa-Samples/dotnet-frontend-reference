using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Directorate.Health.AuthorizationUI.Clients.AuthorizationWebClient.Pages;

/// <inheritdoc />
/// <summary>
/// Handles the final step of a user signout
/// </summary>
[AllowAnonymous]
public class SignedOut : PageModel
{
}
