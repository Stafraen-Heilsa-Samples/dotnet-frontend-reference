namespace Directorate.Health.AuthorizationUI.Pages.Apikeys.Areas.Apikeys.PageModels.Events;

/// <summary>
/// HTMX trigger constants
/// </summary>
public static class HxTriggerAfterSwapEvents
{
    /// <summary>
    /// ViewApikeyScopes
    /// </summary>
    public static class ViewApikeyScopes
    {
        /// <summary>
        /// Signals that Editmode has been triggered
        /// </summary>
        public const string EnterEditMode = "ViewApikeyScopes.EnterEditMode";
    }

    /// <summary>
    /// ViewApikeyScopes
    /// </summary>
    public static class ViewApikeySettings
    {
        /// <summary>
        /// Signals that Editmode has been triggered
        /// </summary>
        public const string EnterEditMode = "ViewApikeySettings.EnterEditMode";
    }
}
