using Directorate.Health.AuthorizationUI.Pages.PagesShared.Enums;
using Microsoft.AspNetCore.Html;

namespace Directorate.Health.AuthorizationUI.Pages.PagesShared.PageModels;

/// <summary>
/// Model for the notification banner
/// </summary>
/// <param name="message">The message shown in the banner</param>
/// <param name="title">The optional title of the banner</param>
/// <param name="severity">The severity of the banner</param>
public class NotificationBannerModel(IHtmlContent message, IHtmlContent? title = null, BannerSeverity severity = BannerSeverity.Default)
{
    /// <summary>
    /// The severity of the banner
    /// </summary>
    public BannerSeverity Severity { get; init; } = severity;

    /// <summary>
    /// Optional title for the message banner
    /// </summary>
    public IHtmlContent? Title { get; init; } = title;

    /// <summary>
    /// The banner message
    /// </summary>
    public IHtmlContent Message { get; init; } = message;
}
