namespace Directorate.Health.AuthorizationUI.Pages.PagesShared.Enums;

/// <summary>
/// Defines the severity level for notification banners displayed in the UI.
/// Each severity level corresponds to a specific visual style (color) that
/// communicates the nature of the message to the user.
/// </summary>
/// <remarks>
/// This enum is used with the <c>_Banner.cshtml</c> partial view to display
/// contextual notifications to users. The severity determines the CSS class
/// applied to the banner, which in turn sets the background color and icon.
/// Banners are typically shown after operations complete to indicate success,
/// failure, or provide informational messages.
/// </remarks>
public enum BannerSeverity
{
    /// <summary>
    /// Default severity level with a purple/neutral visual style.
    /// </summary>
    /// <remarks>
    /// Use this for general notifications that don't fit into other categories.
    /// This is the default value (0) if no severity is explicitly specified.
    /// </remarks>
    Default,

    /// <summary>
    /// Informational severity level with a blue visual style.
    /// </summary>
    /// <remarks>
    /// Use this for neutral informational messages that don't require user action,
    /// such as tips, hints, or status updates.
    /// </remarks>
    Info,

    /// <summary>
    /// Warning severity level with a yellow/amber visual style.
    /// </summary>
    /// <remarks>
    /// Use this for messages that alert users to potential issues or require
    /// attention, but don't indicate a failure. Examples include validation
    /// warnings or deprecation notices.
    /// </remarks>
    Warning,

    /// <summary>
    /// Error severity level with a red visual style.
    /// </summary>
    /// <remarks>
    /// Use this for error messages indicating that an operation failed or
    /// something went wrong. The user should be informed of what failed
    /// and potentially how to resolve the issue.
    /// </remarks>
    Error,

    /// <summary>
    /// Success severity level with a green visual style.
    /// </summary>
    /// <remarks>
    /// Use this for messages confirming that an operation completed successfully,
    /// such as "User created successfully" or "Changes saved".
    /// </remarks>
    Success,
}
