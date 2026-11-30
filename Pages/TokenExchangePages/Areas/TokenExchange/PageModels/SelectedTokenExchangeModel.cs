using System.ComponentModel;
using Directorate.Health.AuthorizationUI.Pages.PagesShared.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Directorate.Health.AuthorizationUI.Pages.TokenExchange.Areas.TokenExchange.PageModels;

/// <summary>
/// View model that holds the selected token exchange data for display, editing, and creation operations.
/// This model is used by the partial views in the TokenExchange section, specifically
/// <c>_DisplayTokenExchange.cshtml</c> for read-only display and <c>_EditTokenExchange.cshtml</c> for
/// create and edit operations.
/// </summary>
/// <remarks>
/// The model encapsulates both the token exchange entity and the dropdown data needed for application
/// association. Token exchanges define trusted external identity providers that can exchange their
/// tokens for Authorization Service tokens, enabling federated authentication scenarios.
/// Each token exchange can be associated with specific applications to control which systems
/// accept tokens from that provider.
/// </remarks>
public sealed class SelectedTokenExchangeModel
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SelectedTokenExchangeModel"/> class with default values.
    /// Creates an empty model with <see cref="ModelAction.Undefined"/> as the action and
    /// a new empty <see cref="Authorization.Contracts.Authorization.Tokens.TokenExchange"/> instance
    /// with an empty Name string.
    /// </summary>
    /// <remarks>
    /// This constructor is typically used for model binding scenarios where the properties
    /// will be populated from form data during POST requests.
    /// </remarks>
    public SelectedTokenExchangeModel()
        : this(ModelAction.Undefined, new Authorization.Contracts.Authorization.Tokens.TokenExchange
                                      {
                                          Name = string.Empty,
                                      })
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SelectedTokenExchangeModel"/> class with the
    /// specified action and token exchange entity.
    /// </summary>
    /// <param name="action">
    /// The <see cref="ModelAction"/> indicating the operation being performed:
    /// <see cref="ModelAction.View"/> for read-only display,
    /// <see cref="ModelAction.Create"/> for creating a new token exchange, or
    /// <see cref="ModelAction.Edit"/> for editing an existing token exchange.
    /// </param>
    /// <param name="exchange">
    /// The <see cref="Authorization.Contracts.Authorization.Tokens.TokenExchange"/> entity to be
    /// displayed or edited. This object contains token exchange configuration such as Name,
    /// Description, JWKS URL, JWT issuer, claim mappings, Enabled status, and associated applications.
    /// </param>
    public SelectedTokenExchangeModel(ModelAction action, Authorization.Contracts.Authorization.Tokens.TokenExchange exchange)
    {
        Action = action;
        Selected = exchange;
    }

    /// <summary>
    /// Gets or sets the action that is being performed with the token exchange.
    /// </summary>
    /// <value>
    /// A <see cref="ModelAction"/> enum value indicating the current operation mode.
    /// </value>
    /// <remarks>
    /// This property determines how the partial views render the token exchange data:
    /// <see cref="ModelAction.View"/> renders read-only display fields,
    /// <see cref="ModelAction.Create"/> renders editable fields for new token exchange creation
    /// (hides audit fields since they don't exist yet),
    /// <see cref="ModelAction.Edit"/> renders editable fields including audit information.
    /// </remarks>
    public ModelAction Action { get; set; }

    /// <summary>
    /// Gets or sets the token exchange entity that is being viewed, created, or edited.
    /// </summary>
    /// <value>
    /// A <see cref="Authorization.Contracts.Authorization.Tokens.TokenExchange"/> object containing
    /// the token exchange's configuration including Id, Name, Description, ExchangeType, JwksUrl,
    /// JwksRetentionHours, JwtNationalIdClaimName, JwtIssuer, Enabled status, audit fields,
    /// and associated ApplicationIds array.
    /// </value>
    /// <remarks>
    /// The <see cref="BindableAttribute"/> with <see cref="BindingDirection.TwoWay"/> enables
    /// automatic model binding from form submissions back to this property in ASP.NET Razor Pages.
    /// When in <see cref="ModelAction.Create"/> mode, the Id should be 0.
    /// </remarks>
    [Bindable(true, BindingDirection.TwoWay)]
    public Authorization.Contracts.Authorization.Tokens.TokenExchange Selected { get; set; }

    /// <summary>
    /// Gets or sets the list of all available applications in the system for dropdown binding.
    /// </summary>
    /// <value>
    /// A <see cref="SelectList"/> containing Application objects with Id as the value field
    /// and Name as the display text, or <c>null</c> when in View mode where application
    /// selection is not needed.
    /// </value>
    /// <remarks>
    /// This list is populated by <see cref="Managers.AuthManager.Interfaces.IApplicationManager.GetApplicationsAsync"/>
    /// and is used in the edit partial for selecting which applications should accept tokens
    /// from this token exchange provider. Multiple applications can be associated with a single
    /// token exchange.
    /// </remarks>
    public SelectList? AllApplications { get; set; }
}
