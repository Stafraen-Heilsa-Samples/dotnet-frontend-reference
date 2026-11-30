using System.ComponentModel;
using Directorate.Health.Authorization.Contracts.Responses.Authorization.CrossDomain;
using Directorate.Health.AuthorizationUI.Managers.AuthManager.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Directorate.Health.AuthorizationUI.Pages.CrossDomain.Areas.CrossDomain.Pages;

/// <summary>
/// Razor Page model for listing all cross-domain SSO registrations.
/// </summary>
public class Index(ICrossDomainManager crossDomainManager)
    : PageModel
{
    /// <summary>
    /// List of all cross-domain registrations to show on the page.
    /// </summary>
    [Bindable(BindableSupport.Yes, BindingDirection.TwoWay)]
    public CrossDomainRegistrationResponse[] RegistrationList { get; set; } = [];

    /// <summary>
    /// Renders the page, listing all cross-domain registrations.
    /// </summary>
    /// <returns>The page result.</returns>
    public async Task<IActionResult> OnGetAsync()
    {
        RegistrationList = await crossDomainManager.GetRegistrationsAsync();
        return Page();
    }

    /// <summary>
    /// Handles PATCH requests to enable a cross-domain registration.
    /// </summary>
    /// <param name="registrationId">The ID of the registration to enable.</param>
    /// <returns>A partial view of the updated list row.</returns>
    public async Task<IActionResult> OnPatchEnableRegistrationAsync(long? registrationId)
    {
        if (registrationId is not > 0)
        {
            return NotFound();
        }

        var registration = await crossDomainManager.GetRegistrationAsync(registrationId.Value);
        if (registration == null)
        {
            return NotFound();
        }

        var updated = await crossDomainManager.UpdateRegistrationAsync(
            registrationId.Value,
            registration.ApplicationId,
            registration.RedirectUri,
            (int)registration.RedirectMode,
            registration.CodeTtlSeconds,
            registration.ClockSkewSeconds,
            true,
            registration.Description);

        return Partial(Partials.CrossDomain.Index.CrossDomainRegistrationsListRow, updated ?? registration);
    }

    /// <summary>
    /// Handles PATCH requests to disable a cross-domain registration.
    /// </summary>
    /// <param name="registrationId">The ID of the registration to disable.</param>
    /// <returns>A partial view of the updated list row.</returns>
    public async Task<IActionResult> OnPatchDisableRegistrationAsync(long? registrationId)
    {
        if (registrationId is not > 0)
        {
            return NotFound();
        }

        var registration = await crossDomainManager.GetRegistrationAsync(registrationId.Value);
        if (registration == null)
        {
            return NotFound();
        }

        var updated = await crossDomainManager.UpdateRegistrationAsync(
            registrationId.Value,
            registration.ApplicationId,
            registration.RedirectUri,
            (int)registration.RedirectMode,
            registration.CodeTtlSeconds,
            registration.ClockSkewSeconds,
            false,
            registration.Description);

        return Partial(Partials.CrossDomain.Index.CrossDomainRegistrationsListRow, updated ?? registration);
    }
}
