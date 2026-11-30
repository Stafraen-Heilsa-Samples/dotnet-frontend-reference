using System.Diagnostics.CodeAnalysis;

namespace Directorate.Health.AuthorizationUI.Core.Providers.Interfaces;

/// <summary>
/// Provides dependency injection-friendly functionality for JSON serialization and deserialization.
/// This interface abstracts the JSON serialization mechanism to allow for consistent usage
/// across the application and easier testing through mocking.
/// </summary>
/// <remarks>
/// Implementations typically wrap <see cref="System.Text.Json.JsonSerializer"/> but could use
/// other serialization libraries. This abstraction is particularly useful for session storage
/// where objects need to be serialized to strings for storage and deserialized on retrieval.
/// </remarks>
public interface IJsonSerializer
{
    /// <summary>
    /// Serializes the provided value to a JSON string representation.
    /// </summary>
    /// <typeparam name="TValue">The type of the value to serialize.</typeparam>
    /// <param name="value">The value to convert to JSON. Can be any serializable type.</param>
    /// <returns>
    /// A JSON <see cref="string"/> representation of the value. The format follows
    /// standard JSON conventions with proper escaping of special characters.
    /// </returns>
    /// <remarks>
    /// The serialization behavior (such as property naming policy, null handling, etc.)
    /// depends on the implementation. Ensure consistent serializer settings are used
    /// when serializing and deserializing the same data.
    /// </remarks>
    public string Serialize<TValue>(TValue value);

    /// <summary>
    /// Deserializes a JSON string into an instance of the specified type.
    /// </summary>
    /// <typeparam name="TValue">The type to deserialize the JSON value into.</typeparam>
    /// <param name="json">
    /// The JSON text to parse. Must be valid JSON that can be deserialized into
    /// <typeparamref name="TValue"/>.
    /// </param>
    /// <returns>
    /// A <typeparamref name="TValue"/> instance populated from the JSON data,
    /// or <c>null</c> if the JSON represents a null value or deserialization fails
    /// for nullable types.
    /// </returns>
    /// <remarks>
    /// The <see cref="StringSyntaxAttribute"/> on the parameter enables IDE support
    /// for JSON syntax highlighting and validation in string literals passed to this method.
    /// </remarks>
    public TValue? Deserialize<TValue>([StringSyntax(StringSyntaxAttribute.Json)] string json);
}
