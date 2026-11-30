using Directorate.Health.AuthorizationUI.Core.Providers.Interfaces.Providers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Directorate.Health.AuthorizationUI.Clients.AuthorizationWebClient.Pages;

/// <inheritdoc />
public class Index : PageModel
{
    /// <summary>
    /// Handles language switches
    /// </summary>
    /// <param name="culture"></param>
    /// <param name="returnUrl"></param>
    /// <returns></returns>
    public IActionResult OnPostSetLanguage(string culture, string returnUrl)
    {
        Response.Cookies.Append(
                                CookieRequestCultureProvider.DefaultCookieName,
                                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                                new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) });

        return LocalRedirect(returnUrl);
    }

    /// <summary>
    /// Performs a logout and destroys the session cookies
    /// .AspNetCore.Culture
    /// </summary>
    /// <returns></returns>
    public async Task OnGetLogoutAsync()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignOutAsync(OpenIdConnectDefaults.AuthenticationScheme);

        // Delete all cookies
        if (HttpContext.Request.Cookies.Count > 0)
        {
            // Do not clear out all cookies, retain the language selection that the user chose
            var siteCookies = HttpContext.Request.Cookies.Where(c => !c.Key.StartsWith(".AspNetCore.Culture"));
            foreach (var cookie in siteCookies)
            {
                Response.Cookies.Delete(cookie.Key);
            }
        }

        HttpContext.Session.Clear();

        // Note: This function must not do any redirects or return any value,
        // island.is handles the redirect according to the configuration it has
    }
}
