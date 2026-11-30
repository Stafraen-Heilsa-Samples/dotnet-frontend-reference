using System.Runtime.CompilerServices;

namespace Directorate.Health.AuthorizationUI.Core.Configuration.Exceptions;

/// <inheritdoc />
/// <summary>
/// Provides extended argument validation methods similar to <see cref="ArgumentException.ThrowIfNullOrEmpty"/>.
/// This class contains static helper methods for common argument validation scenarios not covered
/// by the standard <see cref="ArgumentException"/> class.
/// </summary>
public class ArgumentExtendedException : ArgumentException
{
    /// <summary>
    /// Throws an <see cref="ArgumentException"/> if <paramref name="other"/> contains <paramref name="value"/>.
    /// </summary>
    /// <param name="value">The substring value to check for within <paramref name="other"/>.</param>
    /// <param name="other">The string to check for containment of <paramref name="value"/>.</param>
    /// <param name="paramName">
    /// The name of the parameter being validated. This is automatically populated by the compiler
    /// using <see cref="CallerArgumentExpressionAttribute"/> if not explicitly provided.
    /// </param>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="other"/> is not null and contains <paramref name="value"/>.
    /// </exception>
    /// <remarks>
    /// This method is useful for validating that certain substrings are not present in input values,
    /// such as ensuring path separators or special characters are not included in identifiers.
    /// </remarks>
    public static void ThrowIfContains(string value, string other, [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        if (other != null && other.Contains(value))
        {
            throw new ArgumentException($"{other} must not contain {value}", paramName);
        }
    }
}
