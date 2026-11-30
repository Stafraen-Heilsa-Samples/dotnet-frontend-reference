using System.ComponentModel;
using Directorate.Health.Authorization.Contracts.Authorization.Applications;
using Directorate.Health.Authorization.Contracts.Authorization.Tokens;
using Directorate.Health.Authorization.Contracts.Authorization.Users;
using Directorate.Health.AuthorizationUI.Managers.AuthManager.Interfaces;
using Directorate.Health.AuthorizationUI.Pages.PagesShared.Enums;
using Directorate.Health.AuthorizationUI.Pages.TokenExchange.Areas.TokenExchange.PageModels;
using Directorate.Health.Library.AspRclExtensions.Pages;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;

namespace Directorate.Health.AuthorizationUI.Pages.TokenExchange.Areas.TokenExchange.Pages;

/// <summary>
/// Razor Page model for viewing and managing token exchange configurations.
/// Handles display, creation, and editing of token exchanges that define trusted external
/// identity providers for federated authentication scenarios.
/// </summary>
/// <remarks>
/// This page model supports three modes of operation controlled by the <see cref="SelectedTokenExchangeModel.Action"/>:
/// <see cref="ModelAction.View"/> for read-only display of a token exchange,
/// <see cref="ModelAction.Create"/> for creating new token exchanges, and
/// <see cref="ModelAction.Edit"/> for modifying existing token exchanges.
/// The page uses HTMX for dynamic partial updates, returning partial views for edit operations
/// to enable inline editing without full page reloads.
/// </remarks>
/// <param name="logger">The logging abstraction used for operational diagnostics.</param>
/// <param name="tokenExchangeManager">
/// The manager service for token exchange business operations.
/// </param>
/// <param name="applicationManager">
/// The manager service for retrieving available applications for association with token exchanges.
/// </param>
public class ViewTokenExchange(
    ILogger<ViewTokenExchange> logger,
    ITokenExchangeManager tokenExchangeManager,
    IApplicationManager applicationManager)
    : PageModel
{
    /// <summary>
    /// Gets the view model containing the token exchange data and dropdown lists for the page.
    /// </summary>
    /// <value>
    /// A <see cref="SelectedTokenExchangeModel"/> containing the selected token exchange entity,
    /// the current action mode, and available applications for dropdown binding.
    /// May be <c>null</c> if the page has not been initialized.
    /// </value>
    /// <remarks>
    /// The <see cref="BindableAttribute"/> with <see cref="BindingDirection.TwoWay"/> enables
    /// automatic model binding from form submissions. The private setter ensures the model
    /// is only set by the page handlers.
    /// </remarks>
    [Bindable(true, BindingDirection.TwoWay)]
    public SelectedTokenExchangeModel? PageModel { get; private set; }

    /// <summary>
    /// Handles GET requests to view a specific token exchange in read-only mode.
    /// </summary>
    /// <param name="tokenExchangeId">
    /// The unique identifier of the token exchange to display, provided via query string.
    /// </param>
    /// <returns>
    /// A <see cref="PageResult"/> displaying the token exchange if found,
    /// or a <see cref="NotFoundResult"/> if no token exchange exists with the specified ID.
    /// </returns>
    /// <remarks>
    /// This is the default handler for the page. It retrieves the token exchange and
    /// initializes the <see cref="PageModel"/> in <see cref="ModelAction.View"/> mode,
    /// which renders the token exchange data as read-only display fields.
    /// </remarks>
    public async Task<IActionResult> OnGetAsync([FromQuery] long tokenExchangeId)
    {
        var found = await tokenExchangeManager.GetTokenExchangeAsync(tokenExchangeId);
        if (found == null)
        {
            return NotFound();
        }

        // Get the necessary apikey info to display the page only
        PageModel = new SelectedTokenExchangeModel(ModelAction.View, found);

        return Page();
    }

    /// <summary>
    /// Handles GET requests to initialize the page for creating a new token exchange.
    /// </summary>
    /// <returns>
    /// A <see cref="PageResult"/> with the page initialized in create mode,
    /// including a new empty token exchange entity and populated application dropdown.
    /// </returns>
    /// <remarks>
    /// This handler is invoked via the <c>?handler=CreateTokenExchange</c> query parameter.
    /// It creates a new <see cref="SelectedTokenExchangeModel"/> in <see cref="ModelAction.Create"/>
    /// mode with a default-enabled empty token exchange and populates the applications dropdown
    /// for associating the new token exchange with specific applications.
    /// </remarks>
    public async Task<IActionResult> OnGetCreateTokenExchangeAsync()
    {
        var apps = await applicationManager.GetApplicationsAsync();
        PageModel = new SelectedTokenExchangeModel(ModelAction.Create,
                                                   new Authorization.Contracts.Authorization.Tokens.TokenExchange { Id = 0, Name = string.Empty, Enabled = true })
                    {
                        AllApplications = new SelectList(apps, nameof(Application.Id), nameof(Application.Name)),
                    };
        return Page();
    }

    /// <summary>
    /// Handles GET requests to retrieve the edit partial view for an existing token exchange.
    /// </summary>
    /// <param name="tokenExchangeId">
    /// The unique identifier of the token exchange to edit, provided via query string
    /// with the name "TokenExchangeId".
    /// </param>
    /// <returns>
    /// A <see cref="PartialViewResult"/> containing the edit form partial if the token exchange is found,
    /// or a <see cref="NotFoundResult"/> if no token exchange exists with the specified ID.
    /// </returns>
    /// <remarks>
    /// This handler is invoked via the <c>?handler=EditTokenExchange</c> query parameter,
    /// typically from an HTMX request. It returns only the edit partial view
    /// (<see cref="Partials.TokenExchange.ViewTokenExchange.EditTokenExchange"/>) rather than
    /// the full page, enabling inline editing without a full page reload. The partial includes
    /// the populated applications dropdown for modifying application associations.
    /// </remarks>
    public async Task<IActionResult> OnGetEditTokenExchangeAsync([FromQuery(Name = "TokenExchangeId")] long tokenExchangeId)
    {
        var found = await tokenExchangeManager.GetTokenExchangeAsync(tokenExchangeId);
        if (found == null)
        {
            return NotFound();
        }

        var apps = await applicationManager.GetApplicationsAsync();

        var model = new SelectedTokenExchangeModel(ModelAction.Edit, found)
                    {
                        AllApplications = new SelectList(apps, nameof(Application.Id), nameof(Application.Name)),
                    };

        return Partial(Partials.TokenExchange.ViewTokenExchange.EditTokenExchange, model);
    }

    /// <summary>
    /// Handles PUT requests to create or update a token exchange configuration.
    /// The operation performed depends on the <see cref="SelectedTokenExchangeModel.Action"/> value
    /// in the submitted model.
    /// </summary>
    /// <param name="updatedModel">
    /// The form-bound model containing the token exchange data and the action to perform.
    /// When <see cref="SelectedTokenExchangeModel.Action"/> is <see cref="ModelAction.Create"/>,
    /// a new token exchange is created. For any other action value, an existing token exchange is updated.
    /// </param>
    /// <param name="applications">
    /// The collection of applications to associate with the token exchange, submitted from the form.
    /// Rows without a selected application are ignored and at least one application is required.
    /// This collection is deduplicated by ID before being passed to the manager layer. The resulting
    /// array completely replaces any existing application associations; applications not included
    /// in this collection will be disassociated from the token exchange.
    /// </param>
    /// <returns>
    /// A <see cref="BadRequestResult"/> if the model is null or validation fails,
    /// a <see cref="NotFoundResult"/> if the token exchange cannot be found after modification,
    /// or a <see cref="PartialViewResult"/> containing the display partial with the updated token exchange.
    /// </returns>
    /// <remarks>
    /// This handler is invoked via HTMX PUT requests from the edit form. It performs different
    /// validation depending on the action:
    /// For <see cref="ModelAction.Create"/>: The token exchange ID must be 0 and name is required.
    /// For updates: The token exchange ID must be greater than 0.
    /// After successful creation or update, the handler returns the display partial view
    /// (<see cref="Partials.TokenExchange.ViewTokenExchange.DisplayTokenExchange"/>) to replace
    /// the edit form, enabling seamless inline editing without full page reloads.
    /// The application associations are handled as a complete replacement: the form must submit
    /// all desired applications, and any applications not submitted will be removed from the
    /// token exchange's associations.
    /// </remarks>
    public async Task<IActionResult> OnPutUpdateTokenExchangeAsync(
        [FromForm] SelectedTokenExchangeModel? updatedModel,
        IEnumerable<Application> applications)
    {
        if (updatedModel == null)
        {
            return BadRequest();
        }

        // Transform and de-duplicate the application list, rows where no application was picked are ignored
        var applicationIds = applications?.Select(x => x.Id).Where(x => x > 0).Distinct().ToArray() ?? [];

        // A token exchange without an application cannot issue tokens, so refuse to save it
        if (applicationIds.Length == 0)
        {
            return BadRequest("Select at least one application before saving the token exchange.");
        }

        var exchange = updatedModel.Selected;
        if (exchange.ExchangeType == TokenExchangeType.JWKS && string.IsNullOrWhiteSpace(exchange.JwksUrl))
        {
            return BadRequest("A JWKS token exchange needs a JWKS url, or change the type to Hekla.");
        }

        Authorization.Contracts.Authorization.Tokens.TokenExchange? updatedExchange = null;

        // If creating a new Token Exchange
        if (updatedModel.Action == ModelAction.Create)
        {
            if (exchange.Id > 0 ||
                string.IsNullOrWhiteSpace(exchange.Name))
            {
                return BadRequest("No id can be present when creating, name is mandatory");
            }

            updatedExchange = await tokenExchangeManager.CreateTokenExchangeAsync(exchange.Name,
                                                                                  exchange.Description,
                                                                                  exchange.ExchangeType,
                                                                                  exchange.JwksUrl,
                                                                                  exchange.JwtIssuer,
                                                                                  exchange.JwtAudience,
                                                                                  exchange.JwksRetentionHours,
                                                                                  exchange.JwtNationalIdClaimName,
                                                                                  applicationIds,
                                                                                  exchange.JwtPatientNationalIdClaimName,
                                                                                  exchange.JwtUiLanguageClaimName);
        }
        else
        {
            if (exchange.Id <= 0)
            {
                return BadRequest("Id must be present if updating");
            }

            // Normalize null to empty string for clearable fields so the backend
            // distinguishes "not provided" (null = keep current) from "explicitly cleared" (empty = clear value)
            updatedExchange = await tokenExchangeManager.UpdateTokenExchangeAsync(exchange.Id,
                                                                                  exchange.Name,
                                                                                  exchange.Description,
                                                                                  exchange.ExchangeType,
                                                                                  exchange.Enabled,
                                                                                  exchange.JwksUrl,
                                                                                  exchange.JwtIssuer ?? string.Empty,
                                                                                  exchange.JwtAudience ?? string.Empty,
                                                                                  exchange.JwksRetentionHours,
                                                                                  exchange.JwtNationalIdClaimName ?? string.Empty,
                                                                                  applicationIds,
                                                                                  exchange.JwtPatientNationalIdClaimName ?? string.Empty,
                                                                                  exchange.JwtUiLanguageClaimName ?? string.Empty);
        }

        if (updatedExchange == null)
        {
            return NotFound("Token exchange could not be found after it was modified. This is a system error.");
        }

        PageModel = new SelectedTokenExchangeModel(ModelAction.View, updatedExchange);
        return Partial(Partials.TokenExchange.ViewTokenExchange.DisplayTokenExchange, PageModel);
    }

    /// <summary>
    /// Handles GET requests to add a new application association row to the token exchange edit form.
    /// Returns a partial view containing an empty application row with a populated dropdown.
    /// </summary>
    /// <param name="tokenExchangeId">
    /// The unique identifier of the token exchange being edited. This parameter is currently
    /// not used in the implementation but is included for potential future use cases such as
    /// filtering available applications based on the token exchange context.
    /// </param>
    /// <returns>
    /// A <see cref="PartialViewResult"/> containing the application list row partial
    /// (<see cref="Partials.TokenExchange.ViewTokenExchange.EditTokenExchangeApplicationListRow"/>)
    /// with a placeholder <see cref="Application"/> (Id = 0) and ViewBag data including
    /// <c>IsNewRow = true</c> and a <see cref="SelectList"/> of all available applications.
    /// </returns>
    /// <remarks>
    /// This handler is invoked via HTMX GET requests when the user clicks "Add Application"
    /// in the token exchange edit form. The returned partial is typically inserted before
    /// the add button using <c>hx-swap="beforebegin"</c>. The <c>IsNewRow</c> ViewBag flag
    /// allows the partial view to render differently for newly added rows versus existing
    /// application associations. The placeholder Application with Id = 0 indicates that
    /// no application has been selected yet; the user must select an application from the
    /// dropdown before saving the form.
    /// </remarks>
    public async Task<IActionResult> OnGetAddNewAppToTokenExchangeAsync(long tokenExchangeId)
    {
        var apps = await applicationManager.GetApplicationsAsync();
        return Partial(Partials.TokenExchange.ViewTokenExchange.EditTokenExchangeApplicationListRow, new Application { Id = 0 })
            .WithViewBag(new
                         {
                             IsNewRow = true,
                             AllApplications = new SelectList(apps, nameof(Application.Id), nameof(Application.Name)),
                         });
    }

    /// <summary>
    /// Permanently deletes the specified token exchange from the system.
    /// Requires user confirmation via HTMX hx-confirm before execution.
    /// </summary>
    /// <param name="tokenExchangeId">The id of the token exchange to delete.</param>
    /// <returns>Redirects to the token exchange list on success.</returns>
    public async Task<IActionResult> OnDeleteTokenExchangeAsync([FromQuery] long tokenExchangeId)
    {
        logger.LogInformation("Delete TokenExchange with id {TokenExchangeId}", tokenExchangeId);

        var found = await tokenExchangeManager.GetTokenExchangeAsync(tokenExchangeId);
        if (found == null)
        {
            return NotFound();
        }

        try
        {
            await tokenExchangeManager.DeleteTokenExchangeAsync(tokenExchangeId);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to delete token exchange with id {TokenExchangeId}", tokenExchangeId);
            return StatusCode(StatusCodes.Status502BadGateway, "Failed to delete the token exchange. The backend service denied the request.");
        }

        Response.Headers["HX-Redirect"] = "/TokenExchange";
        return new OkResult();
    }

    /// <summary>
    /// Handles POST requests to force-refresh the JWKS cache for a specific token exchange.
    /// </summary>
    /// <param name="tokenExchangeId">
    /// The unique identifier of the token exchange whose JWKS cache should be refreshed.
    /// </param>
    /// <returns>
    /// A <see cref="PartialViewResult"/> containing the display partial with the refreshed token exchange,
    /// or a <see cref="NotFoundResult"/> if the token exchange cannot be found.
    /// </returns>
    public async Task<IActionResult> OnPostRefreshJwksCacheAsync([FromForm] long tokenExchangeId)
    {
        var refreshed = await tokenExchangeManager.RefreshJwksCacheAsync(tokenExchangeId);
        if (!refreshed)
        {
            return new ObjectResult($"Failed to refresh JWKS cache for token exchange {tokenExchangeId}") { StatusCode = 500 };
        }

        var found = await tokenExchangeManager.GetTokenExchangeAsync(tokenExchangeId);
        if (found == null)
        {
            return NotFound();
        }

        PageModel = new SelectedTokenExchangeModel(ModelAction.View, found);
        return Partial(Partials.TokenExchange.ViewTokenExchange.DisplayTokenExchange, PageModel);
    }
}
