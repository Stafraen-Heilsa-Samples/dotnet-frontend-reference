namespace Directorate.Health.AuthorizationUI.Core.Configuration;

/// <summary>
/// Configuration settings for controlling access permissions to the Authorization UI application.
/// This class defines which users are allowed to access the administrative interface.
/// </summary>
/// <remarks>
/// This configuration is bound from the application settings using the section name
/// defined in <see cref="SectionName"/>. Access control is enforced at the application
/// level based on the authenticated user's national ID (kennitala) being present in
/// the <see cref="Grant"/> array.
/// </remarks>
public class PermissionsConfiguration
{
    /// <summary>
    /// The name of the configuration section in appsettings.json that contains
    /// the permission settings.
    /// </summary>
    /// <value>The string literal "Permissions".</value>
    public const string SectionName = "Permissions";

    /// <summary>
    /// Gets or sets the list of national IDs (kennitölur) that are granted access to the application.
    /// </summary>
    /// <value>
    /// An array of national ID strings. Each string should be a valid Icelandic kennitala.
    /// </value>
    /// <remarks>
    /// Only users whose authenticated national ID appears in this array will be permitted
    /// to access the Authorization UI. If a user authenticates via island.is but their
    /// national ID is not in this list, they will be denied access and an
    /// <see cref="Exceptions.AuthorizationException"/> may be thrown.
    /// </remarks>
    public required string[] Grant { get; set; }
}
