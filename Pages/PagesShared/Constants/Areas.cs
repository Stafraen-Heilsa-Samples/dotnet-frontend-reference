namespace Directorate.Health.AuthorizationUI.Pages.PagesShared.Constants;

/// <summary>
/// Provides constant values for the Razor Class Library (RCL) area names used throughout the solution.
/// Areas are used to organize Razor Pages into logical groups with separate routing and navigation.
/// </summary>
/// <remarks>
/// These constants are used when generating URLs, configuring navigation, and routing between
/// different sections of the application. Each area corresponds to a separate Razor Class Library
/// project (AuthorizationPages, ApikeysPages, JwtTokens) that is compiled and referenced by
/// the main AuthorizationWebClient application.
/// </remarks>
public static class Areas
{
    /// <summary>
    /// The name of the Authorization area, which contains pages for managing users, roles,
    /// applications, and institutions.
    /// </summary>
    /// <value>The string literal "Authorization".</value>
    /// <remarks>
    /// This area is implemented by the AuthorizationPages Razor Class Library and includes
    /// pages such as Users.cshtml, ViewUser.cshtml, Roles.cshtml, Applications.cshtml,
    /// and Institutions.cshtml.
    /// </remarks>
    public static readonly string Authorization = "Authorization";

    /// <summary>
    /// The name of the Apikeys area, which contains pages for managing API keys, scopes,
    /// and settings.
    /// </summary>
    /// <value>The string literal "Apikeys".</value>
    /// <remarks>
    /// This area is implemented by the ApikeysPages Razor Class Library and includes
    /// pages such as ViewApikey.cshtml, Scopes.cshtml, and Settings.cshtml.
    /// </remarks>
    public static readonly string Apikeys = "Apikeys";

    /// <summary>
    /// The name of the TokenExchange area, which contains pages for managing token exchange
    /// configurations that enable federated authentication with external identity providers.
    /// </summary>
    /// <value>The string literal "TokenExchange".</value>
    /// <remarks>
    /// This area is implemented by the TokenExchangePages Razor Class Library and includes
    /// pages for viewing and configuring token exchanges. Token exchanges define trusted
    /// external identity providers that can exchange their JWT tokens for Authorization Service
    /// tokens, enabling federated authentication scenarios where external systems can authenticate
    /// users through their own identity providers.
    /// </remarks>
    public static readonly string TokenExchange = "TokenExchange";

    /// <summary>
    /// The name of the CrossDomain area, which contains pages for managing cross-domain SSO
    /// registrations that enable single sign-on handoff between trusted domains.
    /// </summary>
    /// <value>The string literal "CrossDomain".</value>
    public static readonly string CrossDomain = "CrossDomain";
}
