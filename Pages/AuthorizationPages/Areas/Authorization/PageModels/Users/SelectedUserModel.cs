using System.ComponentModel;
using Directorate.Health.Authorization.Contracts.Authorization.Roles;
using Directorate.Health.Authorization.Contracts.Authorization.Users;
using Directorate.Health.AuthorizationUI.Pages.PagesShared.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Directorate.Health.AuthorizationUI.Pages.Authorization.Areas.Authorization.PageModels.Users;

/// <summary>
/// View model that holds the selected user data for display and editing operations.
/// This model is used by the partial views in the Users section, specifically
/// <c>_DisplayUser.cshtml</c> for read-only display and <c>_EditUser.cshtml</c> for
/// create and edit operations.
/// </summary>
/// <remarks>
/// The model encapsulates both the user entity and the dropdown data needed for role assignment.
/// When constructed with a user, the constructor normalizes role institution IDs by converting
/// <c>null</c> values to <c>0</c>, which represents "all institutions" in the UI. This normalization
/// is necessary because the API uses <c>null</c> to represent "all institutions" but the UI
/// dropdowns require a numeric value for binding.
/// </remarks>
public sealed class SelectedUserModel
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SelectedUserModel"/> class with default values.
    /// Creates an empty model with <see cref="ModelAction.Undefined"/> as the action and
    /// a new empty <see cref="User"/> instance.
    /// </summary>
    /// <remarks>
    /// This constructor is typically used for model binding scenarios where the properties
    /// will be populated from form data during POST requests.
    /// </remarks>
    public SelectedUserModel()
        : this(ModelAction.Undefined, new User())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SelectedUserModel"/> class with the
    /// specified action and user entity.
    /// </summary>
    /// <param name="action">
    /// The <see cref="ModelAction"/> indicating the operation being performed:
    /// <see cref="ModelAction.View"/> for read-only display,
    /// <see cref="ModelAction.Create"/> for creating a new user, or
    /// <see cref="ModelAction.Edit"/> for editing an existing user.
    /// </param>
    /// <param name="user">
    /// The <see cref="User"/> entity to be displayed or edited. This object contains
    /// user details such as FullName, NationalId, Email, Enabled status, and assigned Roles.
    /// </param>
    /// <remarks>
    /// This constructor normalizes the user's role institution assignments by setting any
    /// <c>null</c> <see cref="UserRole.InstitutionId"/> values to <c>0</c>, which represents
    /// the special "all institutions" value in the UI. This ensures consistent handling
    /// of institution-wide role assignments in the UI dropdowns.
    /// </remarks>
    public SelectedUserModel(ModelAction action, User user)
    {
        Action = action;
        SelectedUser = user;

        // Update user institutions if necessary to account for the special "all" value
        if (user.Roles != null)
        {
            foreach (var role in user.Roles)
            {
                role.InstitutionId ??= 0;
            }
        }
    }

    /// <summary>
    /// Gets or sets the action that is being performed with the user.
    /// </summary>
    /// <value>
    /// A <see cref="ModelAction"/> enum value indicating the current operation mode.
    /// </value>
    /// <remarks>
    /// This property determines how the partial views render the user data:
    /// <see cref="ModelAction.View"/> renders read-only display fields,
    /// <see cref="ModelAction.Create"/> renders editable fields for new user creation (hides audit fields),
    /// <see cref="ModelAction.Edit"/> renders editable fields including audit information.
    /// </remarks>
    public ModelAction Action { get; set; }

    /// <summary>
    /// Gets or sets the user entity that is being viewed, created, or edited.
    /// </summary>
    /// <value>
    /// A <see cref="User"/> object containing the user's details including Id, FullName,
    /// NationalId, Email, Enabled status, audit fields, and Roles array.
    /// </value>
    /// <remarks>
    /// The <see cref="BindableAttribute"/> with <see cref="BindingDirection.TwoWay"/> enables
    /// automatic model binding from form submissions back to this property in ASP.NET Razor Pages.
    /// When in <see cref="ModelAction.Create"/> mode, the Id should be 0.
    /// </remarks>
    [Bindable(true, BindingDirection.TwoWay)]
    public User SelectedUser { get; set; }

    /// <summary>
    /// Gets or sets the list of all available roles in the system for dropdown binding.
    /// </summary>
    /// <value>
    /// A <see cref="SelectList"/> containing Role objects with Id as the value field
    /// and Name as the display text, or <c>null</c> when in View mode where role
    /// selection is not needed.
    /// </value>
    /// <remarks>
    /// This list is populated by <see cref="Managers.AuthManager.Interfaces.IRoleManager.GetRolesAsync"/>
    /// and is used in the <c>_EditUserRolesListRow.cshtml</c> partial for role dropdown selection.
    /// </remarks>
    public SelectList? AllRoles { get; set; }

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
    /// and is used in the <c>_EditUserRolesListRow.cshtml</c> partial for application dropdown selection.
    /// </remarks>
    public SelectList? AllApplications { get; set; }

    /// <summary>
    /// Gets or sets the list of all available institutions in the system for dropdown binding.
    /// </summary>
    /// <value>
    /// A <see cref="SelectList"/> containing Institution objects with Id as the value field
    /// and Name as the display text, or <c>null</c> when in View mode where institution
    /// selection is not needed. The list includes a special "all institutions" entry with Id = 0.
    /// </value>
    /// <remarks>
    /// This list is populated by <see cref="Managers.AuthManager.Interfaces.IInstitutionManager.GetInstitutionsWithAllEntryAsync"/>
    /// which includes the special "all" entry. It is used in the <c>_EditUserRolesListRow.cshtml</c>
    /// partial for institution dropdown selection. Selecting Id = 0 grants the role across all institutions.
    /// </remarks>
    public SelectList? AllInstitutions { get; set; }
}
