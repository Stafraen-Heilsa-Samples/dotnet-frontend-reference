using System.ComponentModel;
using Directorate.Health.AuthorizationUI.Managers.AuthManager.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Directorate.Health.AuthorizationUI.Pages.TokenExchange.Areas.TokenExchange.Pages;

/// <inheritdoc />
public class Index(
    ITokenExchangeManager tokenExchangeManager)
    : PageModel
{
    /// <summary>
    /// List of al token exchanges to show on the page
    /// </summary>
    [Bindable(BindableSupport.Yes, BindingDirection.TwoWay)]
    public Authorization.Contracts.Authorization.Tokens.TokenExchange[] TokenExchangeList { get; set; } = [];

    /// <summary>
    /// Renders the page, listing all applications available
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> OnGetAsync()
    {
        TokenExchangeList = await tokenExchangeManager.GetTokenExchangesAsync();
        return Page();
    }

    /// <summary>
    /// Disables a token exchange
    /// </summary>
    /// <param name="tokenExchangeId"></param>
    /// <returns></returns>
    public async Task<IActionResult> OnPatchDisableTokenExchangeAsync(long? tokenExchangeId)
    {
        if (tokenExchangeId is not > 0)
        {
            return NotFound();
        }

        var tokenExchange = await tokenExchangeManager.UpdateTokenExchangeEnabledStateAsync(tokenExchangeId.Value, enabled: false);
        return Partial(Partials.TokenExchange.Index.TokenExchangesListRow, tokenExchange);
    }

    /// <summary>
    /// Enables a token exchange
    /// </summary>
    /// <param name="tokenExchangeId"></param>
    /// <returns></returns>
    public async Task<IActionResult> OnPatchEnableTokenExchangeAsync(long? tokenExchangeId)
    {
        if (tokenExchangeId is not > 0)
        {
            return NotFound();
        }

        var tokenExchange = await tokenExchangeManager.UpdateTokenExchangeEnabledStateAsync(tokenExchangeId.Value, enabled: true);
        return Partial(Partials.TokenExchange.Index.TokenExchangesListRow, tokenExchange);
    }
}
