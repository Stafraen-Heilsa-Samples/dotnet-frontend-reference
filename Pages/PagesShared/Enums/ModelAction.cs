namespace Directorate.Health.AuthorizationUI.Pages.PagesShared.Enums;

/// <summary>
/// Describes the action being performed with the model data in view models.
/// This enum controls how partial views render their content, determining whether
/// to show read-only display fields or editable input controls.
/// </summary>
/// <remarks>
/// This enum is used throughout the Pages layer in view models such as
/// <c>SelectedUserModel</c> and <c>ViewApikeyModel</c> to control UI rendering behavior.
/// The value affects which partial views are loaded (e.g., <c>_DisplayUser.cshtml</c> vs
/// <c>_EditUser.cshtml</c>) and which buttons are shown (e.g., Edit vs Save/Cancel).
/// When <see cref="Create"/> is set, audit fields (Created, Updated) are typically hidden
/// since they don't exist yet. When <see cref="Edit"/> is set, the entity's ID is used
/// to identify which record to update.
/// </remarks>
public enum ModelAction
{
    /// <summary>
    /// Default/unset action state. Used when the model is initialized but no specific
    /// action has been determined yet.
    /// </summary>
    /// <remarks>
    /// This is the default value (0) and is typically set by the parameterless constructor
    /// of view models. UI code should handle this case gracefully, usually by treating
    /// it similarly to <see cref="View"/>.
    /// </remarks>
    Undefined = 0,

    /// <summary>
    /// Model is presenting data in read-only mode. No editing controls are shown.
    /// </summary>
    /// <remarks>
    /// When this action is set, partial views render data as static text or labels
    /// rather than input fields. Dropdown lists (AllRoles, AllApplications, etc.)
    /// are typically not populated since they're not needed for display.
    /// The UI shows an "Edit" button to transition to <see cref="Edit"/> mode.
    /// </remarks>
    View,

    /// <summary>
    /// Model is being used to create a new entity. Editable input controls are shown.
    /// </summary>
    /// <remarks>
    /// When this action is set, the entity's ID should be 0 or unset. Audit fields
    /// (Created, CreatedBy, Updated, UpdatedBy) are hidden since they will be
    /// populated server-side upon creation. Dropdown lists are populated to allow
    /// selection of related entities. The UI shows "Save" and "Cancel" buttons.
    /// Upon successful creation, the action typically transitions to <see cref="View"/>.
    /// </remarks>
    Create,

    /// <summary>
    /// Model is being used to edit an existing entity. Editable input controls are shown.
    /// </summary>
    /// <remarks>
    /// When this action is set, the entity's ID must be a valid existing ID.
    /// Audit fields are displayed (read-only) to show creation and modification history.
    /// Dropdown lists are populated to allow modification of related entities.
    /// The UI shows "Save", "Cancel", and potentially "Remove" buttons.
    /// Upon successful update, the action typically transitions to <see cref="View"/>.
    /// </remarks>
    Edit,
}
