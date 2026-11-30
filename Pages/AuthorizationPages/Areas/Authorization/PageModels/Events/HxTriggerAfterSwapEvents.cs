namespace Directorate.Health.AuthorizationUI.Pages.Authorization.Areas.Authorization.PageModels.Events;

/// <summary>
/// HTMX trigger constants
/// </summary>
public static class HxTriggerAfterSwapEvents
{
    /// <summary>
    /// Institutions
    /// </summary>
    public static class Institutions
    {
        /// <summary>
        /// Signals that Editmode has been triggered
        /// </summary>
        public const string EnterEditMode = "Institutions.EnterEditMode";
    }

    /// <summary>
    /// ApplicationsList
    /// </summary>
    public static class ApplicationsList
    {
        /// <summary>
        /// Signals that Editmode has been triggered
        /// </summary>
        public const string EnterEditMode = "ApplicationsList.EnterEditMode";
    }

    /// <summary>
    /// RolesList
    /// </summary>
    public static class RolesList
    {
        /// <summary>
        /// Signals that Editmode has been triggered
        /// </summary>
        public const string EnterEditMode = "RolesList.EnterEditMode";
    }
}
