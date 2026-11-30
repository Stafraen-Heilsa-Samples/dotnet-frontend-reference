using Directorate.Health.Authorization.Contracts.Apikeys;

namespace Directorate.Health.AuthorizationUI.Pages.Apikeys.Areas.Apikeys.PageModels.ViewApikey;

/// <summary>
/// Model containing the identity triplet values required when creating a new API key.
/// These three properties together form the unique identifier for an API key in the system.
/// </summary>
/// <remarks>
/// This model is used as a nested property in <see cref="ViewApikeyModel.NewApikeyValues"/>
/// when creating a new API key. The Authority, Environment, and SystemName combination must
/// be unique across all API keys. Once an API key is created, these values become read-only
/// and are stored on the <see cref="Apikey"/> entity itself.
/// None of these values should contain forward slashes as they are used in URL path segments
/// when routing to specific API keys.
/// </remarks>
public class NewApikeyModel
{
    /// <summary>
    /// Gets or sets the authority component of the API key identifier.
    /// </summary>
    /// <value>
    /// A string representing the authority or organization that owns this API key,
    /// or <c>null</c> if not yet specified.
    /// </value>
    /// <remarks>
    /// The authority typically represents the organizational unit or domain that the API key
    /// belongs to. This value must not contain forward slashes as it is used in URL paths.
    /// Together with <see cref="Environment"/> and <see cref="SystemName"/>, this forms
    /// the unique identifier for the API key.
    /// </remarks>
    public string? Authority { get; set; }

    /// <summary>
    /// Gets or sets the environment component of the API key identifier.
    /// </summary>
    /// <value>
    /// A string representing the deployment environment (e.g., "Development", "Staging", "Production"),
    /// or <c>null</c> if not yet specified.
    /// </value>
    /// <remarks>
    /// The environment indicates which deployment context the API key is intended for.
    /// This allows the same system to have different API keys for different environments.
    /// This value must not contain forward slashes as it is used in URL paths.
    /// </remarks>
    public string? Environment { get; set; }

    /// <summary>
    /// Gets or sets the system name component of the API key identifier.
    /// </summary>
    /// <value>
    /// A string representing the name of the system or application that will use this API key,
    /// or <c>null</c> if not yet specified.
    /// </value>
    /// <remarks>
    /// The system name identifies the specific application or service that will authenticate
    /// using this API key. This value must not contain forward slashes as it is used in URL paths.
    /// </remarks>
    public string? SystemName { get; set; }
}
