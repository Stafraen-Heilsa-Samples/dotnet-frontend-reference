using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Directorate.Health.AuthorizationUI.Clients.AuthorizationWebClient.Pages;

/// <summary>
/// Page that handles access denied messages
/// </summary>
[AllowAnonymous]
public class AccessDenied : PageModel
{
}
