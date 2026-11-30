using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Directorate.Health.AuthorizationUI.Clients.AuthorizationWebClient.Pages;

/// <inheritdoc />
[AllowAnonymous]
[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
[IgnoreAntiforgeryToken]
public class Error(ILogger<Error> logger) : PageModel
{
    /// <summary>
    /// The trace request id
    /// </summary>
    public string? RequestId { get; set; }

    /// <summary>
    /// Is there a request id to be shown on the page
    /// </summary>
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

    /// <summary>
    /// The detailed exception message
    /// </summary>
    public string? ExceptionMessage { get; set; }

    /// <summary>
    /// Handling loading of the exception
    /// </summary>
    public void OnGet()
    {
        RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        var exceptionHandlerPathFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
        ExceptionMessage = exceptionHandlerPathFeature?.Error.Message;
        if (exceptionHandlerPathFeature?.Path == "/")
        {
            ExceptionMessage ??= string.Empty;
            ExceptionMessage += " Page: Home.";
        }

        logger.LogError(exceptionHandlerPathFeature?.Error, ExceptionMessage);
    }
}
