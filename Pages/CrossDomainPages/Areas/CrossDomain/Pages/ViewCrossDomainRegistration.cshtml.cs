using System.ComponentModel;
using Directorate.Health.Authorization.Contracts.Authorization.Tokens;
using Directorate.Health.Authorization.Contracts.Responses.Authorization;
using Directorate.Health.Authorization.Contracts.Responses.Authorization.CrossDomain;
using Directorate.Health.AuthorizationUI.Managers.AuthManager.Interfaces;
using Directorate.Health.AuthorizationUI.Pages.CrossDomain.Areas.CrossDomain.PageModels;
using Directorate.Health.AuthorizationUI.Pages.PagesShared.Enums;
using Directorate.Health.AuthorizationUI.Pages.PagesShared.PageModels;
using Directorate.Health.Library.AspRclExtensions.Htmx;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;

namespace Directorate.Health.AuthorizationUI.Pages.CrossDomain.Areas.CrossDomain.Pages;

/// <summary>
/// Razor Page model for viewing, creating, editing, and deleting cross-domain SSO registrations.
/// </summary>
public class ViewCrossDomainRegistration(
    ILogger<ViewCrossDomainRegistration> logger,
    ICrossDomainManager crossDomainManager,
    ITokenExchangeManager tokenExchangeManager)
    : PageModel
{
    /// <summary>
    /// Gets the view model containing the registration data and dropdown lists for the page.
    /// </summary>
    [Bindable(true, BindingDirection.TwoWay)]
    public SelectedCrossDomainRegistrationModel? PageModel { get; private set; }

    /// <summary>
    /// Handles GET requests to view a specific cross-domain registration in read-only mode.
    /// </summary>
    /// <param name="registrationId">The unique identifier of the registration to display.</param>
    /// <returns>A page result or not found.</returns>
    public async Task<IActionResult> OnGetAsync([FromQuery] long registrationId)
    {
        var found = await crossDomainManager.GetRegistrationAsync(registrationId);
        if (found == null)
        {
            return NotFound();
        }

        PageModel = new SelectedCrossDomainRegistrationModel(ModelAction.View, found);
        return Page();
    }

    /// <summary>
    /// Handles GET requests to initialize the page for creating a new cross-domain registration.
    /// </summary>
    /// <returns>A page result with the create form.</returns>
    public async Task<IActionResult> OnGetCreateRegistrationAsync()
    {
        var jwksExchanges = await GetJwksTokenExchangesAsync();
        PageModel = new SelectedCrossDomainRegistrationModel(ModelAction.Create,
            new CrossDomainRegistrationResponse
            {
                ApplicationId = string.Empty,
                RedirectUri = string.Empty,
                RedirectMode = RedirectMode.Redirect,
                CodeTtlSeconds = 60,
                ClockSkewSeconds = 120,
                Enabled = true,
            })
        {
            AllTokenExchanges = new SelectList(jwksExchanges, nameof(TokenExchange.Id), nameof(TokenExchange.Name)),
        };
        return Page();
    }

    /// <summary>
    /// Handles GET requests to retrieve the edit partial view for an existing registration.
    /// </summary>
    /// <param name="registrationId">The unique identifier of the registration to edit.</param>
    /// <returns>A partial view containing the edit form.</returns>
    public async Task<IActionResult> OnGetEditRegistrationAsync([FromQuery(Name = "RegistrationId")] long registrationId)
    {
        var found = await crossDomainManager.GetRegistrationAsync(registrationId);
        if (found == null)
        {
            return NotFound();
        }

        var jwksExchanges = await GetJwksTokenExchangesAsync();

        // Find the selected exchange to check JwtAudience
        string? jwtAudience = null;
        var selectedExchange = jwksExchanges.FirstOrDefault(e => e.Id == found.TokenExchangeId);
        if (selectedExchange != null)
        {
            jwtAudience = selectedExchange.JwtAudience;
        }

        var model = new SelectedCrossDomainRegistrationModel(ModelAction.Edit, found)
        {
            AllTokenExchanges = new SelectList(jwksExchanges, nameof(TokenExchange.Id), nameof(TokenExchange.Name)),
            SelectedTokenExchangeJwtAudience = jwtAudience,
        };

        return Partial(Partials.CrossDomain.ViewCrossDomainRegistration.EditCrossDomainRegistration, model);
    }

    /// <summary>
    /// Handles POST requests to create a new cross-domain registration.
    /// </summary>
    /// <param name="updatedModel">The form-bound model containing the registration data.</param>
    /// <returns>A partial view with the newly created registration in display mode.</returns>
    public async Task<IActionResult> OnPostCreateRegistrationAsync(
        [FromForm] SelectedCrossDomainRegistrationModel? updatedModel)
    {
        if (updatedModel == null)
        {
            return BadRequest();
        }

        var reg = updatedModel.Selected;
        var created = await crossDomainManager.CreateRegistrationAsync(
            reg.TokenExchangeId,
            reg.ApplicationId,
            reg.RedirectUri,
            (int)reg.RedirectMode,
            reg.CodeTtlSeconds,
            reg.ClockSkewSeconds,
            reg.Enabled,
            reg.Description);

        if (created == null)
        {
            return NotFound("Registration could not be created. The backend service returned no result.");
        }

        PageModel = new SelectedCrossDomainRegistrationModel(ModelAction.View, created);
        return Partial(Partials.CrossDomain.ViewCrossDomainRegistration.DisplayCrossDomainRegistration, PageModel);
    }

    /// <summary>
    /// Handles PUT requests to update an existing cross-domain registration.
    /// </summary>
    /// <param name="updatedModel">The form-bound model containing the updated registration data.</param>
    /// <returns>A partial view with the updated registration in display mode.</returns>
    public async Task<IActionResult> OnPutUpdateRegistrationAsync(
        [FromForm] SelectedCrossDomainRegistrationModel? updatedModel)
    {
        if (updatedModel == null)
        {
            return BadRequest();
        }

        var reg = updatedModel.Selected;
        if (reg.Id <= 0)
        {
            return BadRequest("Id must be present when updating");
        }

        var updated = await crossDomainManager.UpdateRegistrationAsync(
            reg.Id,
            reg.ApplicationId,
            reg.RedirectUri,
            (int)reg.RedirectMode,
            reg.CodeTtlSeconds,
            reg.ClockSkewSeconds,
            reg.Enabled,
            reg.Description);

        if (updated == null)
        {
            return NotFound("Registration could not be found after it was modified. This is a system error.");
        }

        PageModel = new SelectedCrossDomainRegistrationModel(ModelAction.View, updated);
        return Partial(Partials.CrossDomain.ViewCrossDomainRegistration.DisplayCrossDomainRegistration, PageModel);
    }

    /// <summary>
    /// Permanently deletes the specified cross-domain registration.
    /// </summary>
    /// <param name="registrationId">The ID of the registration to delete.</param>
    /// <returns>Redirects to the cross-domain registration list on success.</returns>
    public async Task<IActionResult> OnDeleteRegistrationAsync(long? registrationId)
    {
        if (registrationId is not > 0)
        {
            return NotFound();
        }

        logger.LogInformation("Delete CrossDomainRegistration with id {RegistrationId}", registrationId.Value);

        var found = await crossDomainManager.GetRegistrationAsync(registrationId.Value);
        if (found == null)
        {
            return NotFound();
        }

        try
        {
            await crossDomainManager.DeleteRegistrationAsync(registrationId.Value);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to delete cross-domain registration with id {RegistrationId}", registrationId.Value);
            return StatusCode(StatusCodes.Status502BadGateway, "Failed to delete the registration. The backend service denied the request.");
        }

        Response.Headers["HX-Redirect"] = "/CrossDomain";
        return new OkResult();
    }

    /// <summary>
    /// Handles GET requests to check the JwtAudience configuration of a selected TokenExchange.
    /// Returns a warning banner partial if JwtAudience is not configured, or empty content if it is.
    /// </summary>
    /// <param name="tokenExchangeId">The ID of the selected TokenExchange, bound from the select element.</param>
    /// <returns>A partial view with a warning banner or empty content.</returns>
    public async Task<IActionResult> OnGetCheckJwtAudienceAsync(
        [FromQuery(Name = "Selected.TokenExchangeId")] long? tokenExchangeId)
    {
        if (tokenExchangeId is not > 0)
        {
            return Content(string.Empty);
        }

        var jwksExchanges = await GetJwksTokenExchangesAsync();
        var selectedExchange = jwksExchanges.FirstOrDefault(e => e.Id == tokenExchangeId.Value);

        if (selectedExchange == null || !string.IsNullOrEmpty(selectedExchange.JwtAudience))
        {
            return Content(string.Empty);
        }

        return Partial("_NotificationBanner", new NotificationBannerModel(
            new HtmlString("Warning: The selected TokenExchange does not have a JwtAudience configured. Cross-domain SSO requires JwtAudience for secure token validation."),
            severity: BannerSeverity.Warning));
    }

    private async Task<TokenExchange[]> GetJwksTokenExchangesAsync()
    {
        var allExchanges = await tokenExchangeManager.GetTokenExchangesAsync();
        return allExchanges.Where(e => e.ExchangeType == TokenExchangeType.JWKS).ToArray();
    }
}
