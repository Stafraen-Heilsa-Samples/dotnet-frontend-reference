namespace Directorate.Health.AuthorizationUI.Core.Configuration;

/// <inheritdoc />
/// <summary>
/// Configuration settings for connecting to the Authorization Service API.
/// This class extends <see cref="BaseHttpApiConfiguration"/> to provide specific
/// configuration for the Authorization Service backend, including base address,
/// timeout, and authorization header settings.
/// </summary>
/// <remarks>
/// This configuration is bound from the application settings using the section name
/// defined in <see cref="SectionName"/>. The configuration is used by the Repositories
/// layer's ServiceRegistry to configure the HTTP client used for all Authorization Service API calls.
/// </remarks>
public class AuthorizationServiceConfiguration : BaseHttpApiConfiguration
{
    /// <summary>
    /// The name of the configuration section in appsettings.json that contains
    /// the Authorization Service connection settings.
    /// </summary>
    /// <value>The string literal "AuthorizationService".</value>
    /// <remarks>
    /// The configuration section should contain properties inherited from
    /// <see cref="BaseHttpApiConfiguration"/>: BaseAddress, TimeoutSec, and optionally Authorization.
    /// </remarks>
    public const string SectionName = "AuthorizationService";
}
