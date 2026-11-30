namespace Directorate.Health.AuthorizationUI.Core.Configuration.Exceptions;

/// <inheritdoc />
/// <summary>
/// Exception thrown when authentication of token data is rejected or invalid.
/// This exception indicates that the user's identity could not be verified,
/// typically due to an invalid, expired, or missing authentication token.
/// </summary>
/// <remarks>
/// This exception is typically thrown during the authentication process when
/// validating island.is tokens or other authentication mechanisms. It differs
/// from <see cref="AuthorizationException"/> which is thrown when a user is
/// authenticated but lacks permission to access a resource.
/// </remarks>
public class AuthenticationException : Exception
{
    /// <inheritdoc />
    /// <summary>
    /// Initializes a new instance of the <see cref="AuthenticationException"/> class
    /// with no error message.
    /// </summary>
    public AuthenticationException()
    {
    }

    /// <inheritdoc />
    /// <summary>
    /// Initializes a new instance of the <see cref="AuthenticationException"/> class
    /// with a specified error message and optional inner exception.
    /// </summary>
    /// <param name="message">The message that describes the authentication failure.</param>
    /// <param name="innerException">
    /// The exception that is the cause of the current exception, or <c>null</c> if no inner exception is specified.
    /// </param>
    public AuthenticationException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
