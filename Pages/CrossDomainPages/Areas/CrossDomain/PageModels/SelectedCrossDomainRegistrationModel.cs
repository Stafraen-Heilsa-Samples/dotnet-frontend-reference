using System.ComponentModel;
using Directorate.Health.Authorization.Contracts.Responses.Authorization.CrossDomain;
using Directorate.Health.AuthorizationUI.Pages.PagesShared.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Directorate.Health.AuthorizationUI.Pages.CrossDomain.Areas.CrossDomain.PageModels;

/// <summary>
/// View model for displaying, editing, and creating cross-domain SSO registrations.
/// </summary>
public sealed class SelectedCrossDomainRegistrationModel
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SelectedCrossDomainRegistrationModel"/> class.
    /// Creates an empty model with default values for model binding scenarios.
    /// </summary>
    public SelectedCrossDomainRegistrationModel()
        : this(ModelAction.Undefined, new CrossDomainRegistrationResponse
        {
            ApplicationId = string.Empty,
            RedirectUri = string.Empty,
        })
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SelectedCrossDomainRegistrationModel"/> class
    /// with the specified action and registration entity.
    /// </summary>
    /// <param name="action">The operation being performed.</param>
    /// <param name="registration">The registration entity to display or edit.</param>
    public SelectedCrossDomainRegistrationModel(ModelAction action, CrossDomainRegistrationResponse registration)
    {
        Action = action;
        Selected = registration;
    }

    /// <summary>
    /// Gets or sets the action being performed with the registration.
    /// </summary>
    public ModelAction Action { get; set; }

    /// <summary>
    /// Gets or sets the registration entity being viewed, created, or edited.
    /// </summary>
    [Bindable(true, BindingDirection.TwoWay)]
    public CrossDomainRegistrationResponse Selected { get; set; }

    /// <summary>
    /// Gets or sets the list of available JWKS-type token exchanges for dropdown binding.
    /// </summary>
    public SelectList? AllTokenExchanges { get; set; }

    /// <summary>
    /// Gets or sets the JwtAudience value of the currently selected TokenExchange,
    /// used to display a warning when it is empty.
    /// </summary>
    public string? SelectedTokenExchangeJwtAudience { get; set; }
}
