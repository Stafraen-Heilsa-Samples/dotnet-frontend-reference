namespace Directorate.Health.AuthorizationUI.Core.Providers.Interfaces.Providers;

/// <summary>
/// Provides access to the identity information of the currently authenticated user.
/// This interface abstracts the retrieval of user credentials from the HTTP context,
/// enabling consistent access to user information across all layers of the application.
/// </summary>
/// <remarks>
/// The implementation retrieves user information from claims in the current HTTP context.
/// When authenticating via island.is, the claims are populated from the OIDC token.
/// This provider is used throughout the application to identify who is performing
/// actions, particularly for audit trails (e.g., the "IssuedBy" field when creating
/// or updating users and API keys).
/// </remarks>
public interface IAuthenticatedUserProvider
{
    /// <summary>
    /// Gets the username (identifier) of the currently authenticated user.
    /// </summary>
    /// <value>
    /// When authenticating via island.is, this returns the user's national ID (kennitala)
    /// from the "nationalId" claim. Returns <c>null</c> if no user is authenticated or
    /// if the claim is not present.
    /// </value>
    /// <remarks>
    /// This value is used as the "IssuedBy" parameter when creating or updating entities
    /// in the Authorization Service, providing an audit trail of who made changes.
    /// The national ID format is a 10-digit Icelandic kennitala.
    /// </remarks>
    string? UserName { get; }

    /// <summary>
    /// Gets the full name of the currently authenticated user.
    /// </summary>
    /// <value>
    /// The user's full name from the "name" claim, or <c>null</c> if no user is
    /// authenticated or if the claim is not present.
    /// </value>
    /// <remarks>
    /// This value is retrieved from the OIDC token claims when authenticating via island.is.
    /// It may be used for display purposes in the UI to show who is currently logged in.
    /// </remarks>
    string? FullName { get; }
}
