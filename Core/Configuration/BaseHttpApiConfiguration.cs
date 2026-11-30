using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;

namespace Directorate.Health.AuthorizationUI.Core.Configuration;

/// <summary>
/// Base configuration class for all HTTP API connections in the application.
/// Provides common settings for configuring HTTP clients that communicate with backend services.
/// </summary>
/// <remarks>
/// This class serves as the base for service-specific configuration classes such as
/// <see cref="AuthorizationServiceConfiguration"/>. The configuration values are typically
/// bound from appsettings.json and used to configure <see>
///     <cref>HttpClient</cref>
/// </see>
/// instances
/// through the <see>
///     <cref>IHttpClientFactory</cref>
/// </see>
/// pattern.
/// </remarks>
[ExcludeFromCodeCoverage(Justification = "Simple POCO")]
public class BaseHttpApiConfiguration
{
    /// <summary>
    /// Gets or sets the base address of the API endpoint.
    /// </summary>
    /// <value>
    /// A URL string in the form <c>http://api.local/</c> or <c>https://api.example.com/</c>.
    /// </value>
    /// <remarks>
    /// The base address should include the protocol (http/https) and may include a port number.
    /// A trailing slash is automatically added if not present when configuring the HTTP client.
    /// This property is required and must be a valid URL format.
    /// </remarks>
    [Url]
    public required string BaseAddress { get; set; }

    /// <summary>
    /// Gets or sets the timeout for API requests in seconds.
    /// </summary>
    /// <value>
    /// The timeout duration in seconds. Must be at least 1 second. Defaults to 15 seconds.
    /// </value>
    /// <remarks>
    /// This timeout applies to the entire HTTP request/response cycle. If the API does not
    /// respond within this time, the request will be cancelled and an exception will be thrown.
    /// Consider increasing this value for operations that may take longer, such as bulk data operations.
    /// </remarks>
    [Range(1, int.MaxValue)]
    [DefaultValue(15)]
    public int TimeoutSec { get; set; } = 15;

    /// <summary>
    /// Gets or sets the value to be sent in the Authorization header for API requests.
    /// </summary>
    /// <value>
    /// The authorization header value (e.g., "Bearer token123" or "Basic base64credentials"),
    /// or <c>null</c> if no static authorization header should be added.
    /// </value>
    /// <remarks>
    /// When set, this value is added as the Authorization header to all requests made by the
    /// configured HTTP client. If <c>null</c> or whitespace, no Authorization header is added.
    /// For dynamic authorization (e.g., per-request tokens), leave this null and handle
    /// authorization through delegating handlers or per-request configuration.
    /// </remarks>
    public string? Authorization { get; set; } = null;
}
