using System.ComponentModel;
using Directorate.Health.Authorization.Contracts.Apikeys;
using Directorate.Health.AuthorizationUI.Pages.PagesShared.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Directorate.Health.AuthorizationUI.Pages.Apikeys.Areas.Apikeys.PageModels.ViewApikey;

/// <summary>
/// View model that holds the selected API key data for display, editing, and creation operations.
/// This model is used by the partial views in the Apikeys section, specifically
/// <c>_DisplayApikey.cshtml</c> for read-only display and <c>_EditApikey.cshtml</c> for
/// create and edit operations.
/// </summary>
/// <remarks>
/// The model encapsulates both the API key entity and the dropdown data needed for scope
/// and setting assignment. When in <see cref="ModelAction.Create"/> mode, the
/// <see cref="NewApikeyValues"/> property contains the Authority/Environment/SystemName
/// triplet that uniquely identifies the new API key. This class uses a primary constructor
/// to initialize the action and selected API key.
/// </remarks>
/// <param name="action">
/// The <see cref="ModelAction"/> indicating the operation being performed.
/// </param>
/// <param name="selectedApikey">
/// The <see cref="Apikey"/> entity to be displayed or edited.
/// </param>
public class ViewApikeyModel(ModelAction action, Apikey selectedApikey)
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ViewApikeyModel"/> class with default values.
    /// Creates an empty model with <see cref="ModelAction.Undefined"/> as the action and
    /// a new empty <see cref="Apikey"/> instance with an empty Value string.
    /// </summary>
    /// <remarks>
    /// This constructor is typically used for model binding scenarios where the properties
    /// will be populated from form data during POST requests.
    /// </remarks>
    public ViewApikeyModel()
        : this(ModelAction.Undefined, new Apikey { Value = string.Empty })
    {
    }

    /// <summary>
    /// Gets or sets the action that is being performed with the API key.
    /// </summary>
    /// <value>
    /// A <see cref="ModelAction"/> enum value indicating the current operation mode.
    /// </value>
    /// <remarks>
    /// This property determines how the partial views render the API key data:
    /// <see cref="ModelAction.View"/> renders read-only display fields,
    /// <see cref="ModelAction.Create"/> renders editable fields for new API key creation
    /// (shows <see cref="NewApikeyValues"/> fields, hides the generated key value),
    /// <see cref="ModelAction.Edit"/> renders editable fields for existing API keys.
    /// </remarks>
    public ModelAction Action { get; set; } = action;

    /// <summary>
    /// Gets or sets the API key entity that is being viewed, created, or edited.
    /// </summary>
    /// <value>
    /// An <see cref="Apikey"/> object containing the API key's details including Id, Value,
    /// Authority, Environment, SystemName, Description, Enabled status, Expires date,
    /// audit fields, Scopes array, and Settings array.
    /// </value>
    /// <remarks>
    /// The <see cref="BindableAttribute"/> with <see cref="BindingDirection.TwoWay"/> enables
    /// automatic model binding from form submissions back to this property in ASP.NET Razor Pages.
    /// When in <see cref="ModelAction.Create"/> mode, the Id should be 0 and the Value will be
    /// generated server-side upon creation.
    /// </remarks>
    [Bindable(true, BindingDirection.TwoWay)]
    public Apikey SelectedApikey { get; set; } = selectedApikey;

    /// <summary>
    /// Gets or sets the values for creating a new API key, specifically the identity triplet.
    /// </summary>
    /// <value>
    /// A <see cref="NewApikeyModel"/> containing Authority, Environment, and SystemName values
    /// that together form the unique identifier for a new API key, or <c>null</c> when not
    /// in create mode.
    /// </value>
    /// <remarks>
    /// This property is only used when <see cref="Action"/> is <see cref="ModelAction.Create"/>.
    /// The Authority, Environment, and SystemName combination must be unique in the system.
    /// None of these values can contain forward slashes as they are used in URL paths.
    /// </remarks>
    [Bindable(true, BindingDirection.TwoWay)]
    public NewApikeyModel? NewApikeyValues { get; set; }

    /// <summary>
    /// Gets or sets the list of all available scope types in the system for dropdown binding.
    /// </summary>
    /// <value>
    /// A <see cref="SelectList"/> containing ScopeType objects with Id as the value field
    /// and Name as the display text, or <c>null</c> when in View mode where scope
    /// selection is not needed.
    /// </value>
    /// <remarks>
    /// This list is populated by <see cref="Managers.ApikeyManager.Interfaces.IApikeyScopeManager.GetScopesAsync"/>
    /// and is used in the <c>_EditApikeyScopesListRow.cshtml</c> partial for scope dropdown selection.
    /// Scopes define the permissions that the API key will have.
    /// </remarks>
    public SelectList? AllScopes { get; set; }

    /// <summary>
    /// Gets or sets the list of all available setting types in the system for dropdown binding.
    /// </summary>
    /// <value>
    /// A <see cref="SelectList"/> containing SettingType objects with Id as the value field
    /// and Name as the display text, or <c>null</c> when in View mode where setting
    /// selection is not needed.
    /// </value>
    /// <remarks>
    /// This list is populated by <see cref="Managers.ApikeyManager.Interfaces.IApikeySettingManager.GetSettingsAsync"/>
    /// and is used in the <c>_EditApikeySettingsListRow.cshtml</c> partial for setting dropdown selection.
    /// Settings allow key-value configuration pairs to be associated with the API key.
    /// </remarks>
    public SelectList? AllSettings { get; set; }

    /// <summary>
    /// Gets or sets the list of all registered applications (systems) for the system_id dropdown.
    /// </summary>
    /// <value>
    /// A <see cref="SelectList"/> containing Application objects with Name as both the value
    /// and display text, or <c>null</c> when in View mode where system selection is not needed.
    /// </value>
    /// <remarks>
    /// This list is populated by <see cref="Managers.AuthManager.Interfaces.IApplicationManager.GetApplicationsAsync"/>
    /// and is used in the <c>_EditApikey.cshtml</c> partial for the system_id dropdown selection.
    /// The display value of the selected application is stored as the system_id setting value.
    /// </remarks>
    public SelectList? AllApplications { get; set; }

    /// <summary>
    /// Gets or sets the selected system identifier for the API key.
    /// </summary>
    /// <value>
    /// The name of the application/system that this API key grants access to,
    /// or <c>null</c> if no system has been assigned.
    /// </value>
    /// <remarks>
    /// This value is stored as a setting with the name "system_id" on the API key.
    /// The UI treats it specially by displaying it in the main details table and
    /// providing a dropdown for selection, rather than treating it as a generic setting.
    /// </remarks>
    [Bindable(true, BindingDirection.TwoWay)]
    public string? SystemId { get; set; }
}
