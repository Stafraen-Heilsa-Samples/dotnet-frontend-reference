namespace Directorate.Health.AuthorizationUI.Core.Configuration.Exceptions;

/// <summary>
/// Exception thrown when an authenticated user is denied access to the Authorization UI application.
/// This exception indicates that while the user's identity was verified, they do not have
/// permission to access the requested resource or perform the requested action.
/// </summary>
/// <remarks>
/// This exception is typically thrown when a user authenticates successfully via island.is
/// but their national ID is not included in the <see cref="PermissionsConfiguration.Grant"/> list.
/// It differs from <see cref="AuthenticationException"/> which is thrown when the user's
/// identity cannot be verified at all.
/// </remarks>
public class AuthorizationException : Exception
{
    /// <inheritdoc />
    /// <summary>
    /// Initializes a new instance of the <see cref="AuthorizationException"/> class
    /// with no error message.
    /// </summary>
    public AuthorizationException()
    {
    }

    /// <inheritdoc />
    /// <summary>
    /// Initializes a new instance of the <see cref="AuthorizationException"/> class
    /// with a specified error message and optional inner exception.
    /// </summary>
    /// <param name="message">The message that describes the authorization failure.</param>
    /// <param name="innerException">
    /// The exception that is the cause of the current exception, or <c>null</c> if no inner exception is specified.
    /// </param>
    public AuthorizationException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
