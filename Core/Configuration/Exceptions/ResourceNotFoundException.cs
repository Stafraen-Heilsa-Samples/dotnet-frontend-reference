namespace Directorate.Health.AuthorizationUI.Core.Configuration.Exceptions;

/// <summary>
/// Exception thrown when a requested resource cannot be found in the Authorization Service.
/// This exception typically results in a 404 Not Found response being returned to the client.
/// </summary>
/// <remarks>
/// This exception is thrown by the Repositories layer when API calls to the Authorization Service
/// return no results for a specific resource lookup (e.g., user by ID, apikey by ID).
/// It is also thrown when create or update operations fail to return the expected entity,
/// indicating a potential system error where the operation appeared to succeed but the
/// resulting data could not be retrieved.
/// </remarks>
public class ResourceNotFoundException : Exception
{
    /// <inheritdoc />
    /// <summary>
    /// Initializes a new instance of the <see cref="ResourceNotFoundException"/> class
    /// with no error message.
    /// </summary>
    public ResourceNotFoundException()
    {
    }

    /// <inheritdoc />
    /// <summary>
    /// Initializes a new instance of the <see cref="ResourceNotFoundException"/> class
    /// with a specified error message and optional inner exception.
    /// </summary>
    /// <param name="message">The message that describes what resource was not found.</param>
    /// <param name="innerException">
    /// The exception that is the cause of the current exception, or <c>null</c> if no inner exception is specified.
    /// </param>
    public ResourceNotFoundException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
