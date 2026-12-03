using Directorate.Health.Authorization.Contracts.Authorization.Tokens;

namespace Directorate.Health.AuthorizationUI.Managers.AuthManager.Interfaces;

/// <summary>
/// Provides business logic operations for managing token exchange configurations in the Authorization UI.
/// Token exchanges define trusted external identity providers that can exchange their tokens
/// for Authorization Service tokens, enabling federated authentication scenarios.
/// </summary>
/// <remarks>
/// Implementations coordinate with the Repositories layer through
/// <see cref="DataAccess.AuthorizationServiceApiAccess.Auth.Interfaces.ITokenExchangeApiAccess"/>
/// and automatically populate audit fields (UpdatedBy) using the current authenticated user.
/// Token exchanges are used to configure trust relationships with external identity providers,
/// specifying how their JWT tokens should be validated and which applications accept tokens
/// from that provider.
/// </remarks>
public interface ITokenExchangeManager
{
    /// <summary>
    /// Retrieves all token exchange configurations from the Authorization Service.
    /// </summary>
    /// <returns>
    /// An array of all <see cref="TokenExchange"/> entities in the system. Returns an empty array
    /// if no token exchanges exist.
    /// </returns>
    /// <remarks>
    /// The returned token exchanges include their associated application IDs and all
    /// configuration properties such as JWKS URL, issuer, and claim mappings.
    /// </remarks>
    Task<TokenExchange[]> GetTokenExchangesAsync();

    /// <summary>
    /// Retrieves a single token exchange configuration by its unique identifier.
    /// </summary>
    /// <param name="tokenExchangeId">The unique identifier of the token exchange to retrieve.</param>
    /// <returns>
    /// The <see cref="TokenExchange"/> entity if found, or <c>null</c> if no token exchange exists
    /// with the specified ID or if the ID is less than or equal to zero.
    /// </returns>
    /// <remarks>
    /// The returned token exchange includes all configuration properties and associated application IDs.
    /// Unlike the Repositories layer, this method returns <c>null</c> for invalid IDs rather than
    /// throwing an exception.
    /// </remarks>
    Task<TokenExchange?> GetTokenExchangeAsync(long tokenExchangeId);

    /// <summary>
    /// Updates only the enabled state of a token exchange, leaving all other properties unchanged.
    /// </summary>
    /// <param name="tokenExchangeId">The unique identifier of the token exchange to update.</param>
    /// <param name="enabled">
    /// The new enabled state. Set to <c>false</c> to disable the token exchange,
    /// preventing it from accepting any token exchange requests.
    /// </param>
    /// <returns>
    /// The updated <see cref="TokenExchange"/> entity with refreshed data from the server,
    /// or <c>null</c> if the token exchange ID is invalid (less than or equal to zero).
    /// </returns>
    /// <remarks>
    /// This method is useful for quickly enabling or disabling token exchanges without
    /// modifying other configuration properties. The UpdatedBy field is automatically populated
    /// from the current authenticated user. Disabled token exchanges will reject all
    /// token exchange requests from the associated identity provider.
    /// </remarks>
    Task<TokenExchange?> UpdateTokenExchangeEnabledStateAsync(long tokenExchangeId, bool enabled);

    /// <summary>
    /// Creates a new token exchange configuration with the specified properties.
    /// The new token exchange is created in an enabled state by default.
    /// </summary>
    /// <param name="name">
    /// The display name for the token exchange. This is required and must not be null or whitespace.
    /// An <see cref="ArgumentException"/> is thrown if this requirement is not met.
    /// </param>
    /// <param name="description">
    /// An optional description providing additional context about the token exchange configuration.
    /// </param>
    /// <param name="exchangeType">
    /// The type of token exchange, which determines how tokens from this provider are processed.
    /// Different exchange types may require specific combinations of JWKS URL, issuer, and claim
    /// name parameters to function correctly.
    /// </param>
    /// <param name="jwksUrl">
    /// The URL to the JSON Web Key Set (JWKS) endpoint for validating tokens from this provider.
    /// </param>
    /// <param name="jwtIssuer">
    /// The expected issuer (iss) claim value in tokens from this provider.
    /// </param>
    /// <param name="jwtAudience">
    /// The expected audience (aud) claim value in tokens from this provider.
    /// </param>
    /// <param name="jwksRetentionHours">
    /// The number of hours to cache the JWKS before refreshing. Lower values respond faster to
    /// key rotation but increase load on the JWKS endpoint.
    /// </param>
    /// <param name="jwtNationalIdClaimName">
    /// The name of the JWT claim that contains the user's national ID (kennitala) for identity mapping.
    /// </param>
    /// <param name="applicationIds">
    /// The set of application IDs that should accept tokens from this provider. Passing <c>null</c>
    /// is treated as an empty array, meaning no applications will be associated with the token exchange
    /// at creation time. This is important: unlike update operations where <c>null</c> might mean
    /// "no change", here <c>null</c> explicitly means "no applications".
    /// </param>
    /// <param name="jwtPatientNationalIdClaimName">
    /// The name of the JWT claim that contains the patient national ID.
    /// Defaults to "patientNationalId" when not specified.
    /// </param>
    /// <param name="jwtUiLanguageClaimName">
    /// The name of the JWT claim that contains the UI language.
    /// Defaults to "uiLanguage" when not specified.
    /// </param>
    /// <returns>
    /// The newly created <see cref="TokenExchange"/> entity with its assigned ID and all
    /// configuration properties.
    /// </returns>
    /// <remarks>
    /// This method automatically populates the audit "created by" field using the current
    /// authenticated user from <see cref="Core.Providers.Interfaces.Providers.IAuthenticatedUserProvider"/>.
    /// Callers do not need to provide this value and it cannot be overridden.
    /// The <paramref name="applicationIds"/> parameter defines which applications will accept
    /// token exchanges from this provider. When the UI calls this method via
    /// <code>Pages.TokenExchange.Areas.TokenExchange.Pages.ViewTokenExchange.OnPutUpdateTokenExchangeAsync</code>,
    /// the application IDs are extracted from the form submission and deduplicated before being passed here.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// Thrown if <paramref name="name"/> is null or whitespace.
    /// </exception>
    Task<TokenExchange?> CreateTokenExchangeAsync(string name, string? description, TokenExchangeType exchangeType, string? jwksUrl, string? jwtIssuer, string? jwtAudience, int? jwksRetentionHours, string? jwtNationalIdClaimName, long[]? applicationIds, string? jwtPatientNationalIdClaimName = null, string? jwtUiLanguageClaimName = null);

    /// <summary>
    /// Updates an existing token exchange configuration with the specified properties.
    /// Only non-null parameters are included in the update request, except for <paramref name="applicationIds"/>
    /// which has special handling.
    /// </summary>
    /// <param name="exchangeId">
    /// The unique identifier of the token exchange to update. Must be greater than zero.
    /// </param>
    /// <param name="name">
    /// The new display name for the token exchange, or <c>null</c> to leave unchanged.
    /// </param>
    /// <param name="description">
    /// The new description, or <c>null</c> to leave unchanged.
    /// </param>
    /// <param name="exchangeType">
    /// The new exchange type, or <c>null</c> to leave unchanged.
    /// </param>
    /// <param name="enabled">
    /// The new enabled state, or <c>null</c> to leave unchanged. Disabled token exchanges
    /// will reject all token exchange requests from the associated identity provider while
    /// preserving all other configuration.
    /// </param>
    /// <param name="jwksUrl">
    /// The new JWKS URL, or <c>null</c> to leave unchanged.
    /// </param>
    /// <param name="jwtIssuer">
    /// The new expected issuer claim value, or <c>null</c> to leave unchanged.
    /// </param>
    /// <param name="jwtAudience">
    /// The new expected audience claim value, or <c>null</c> to leave unchanged.
    /// </param>
    /// <param name="jwksRetentionHours">
    /// The new JWKS cache retention period in hours, or <c>null</c> to leave unchanged.
    /// </param>
    /// <param name="jwtNationalIdClaimName">
    /// The new national ID claim name, or <c>null</c> to leave unchanged.
    /// </param>
    /// <param name="applicationIds">
    /// The complete set of application IDs that should accept tokens from this provider.
    /// <b>Important:</b> Unlike other parameters, passing <c>null</c> here does NOT mean
    /// "leave unchanged". The implementation converts <c>null</c> to an empty array, which
    /// will clear all existing application associations. To preserve existing associations,
    /// callers must explicitly pass the current set of application IDs. The UI handler
    /// <code>Pages.TokenExchange.Areas.TokenExchange.Pages.ViewTokenExchange.OnPutUpdateTokenExchangeAsync</code>
    /// handles this by always building the complete application ID list from the form submission.
    /// </param>
    /// <param name="jwtPatientNationalIdClaimName">
    /// The name of the JWT claim that contains the patient national ID,
    /// or <c>null</c> to leave unchanged. Defaults to "patientNationalId" when not specified.
    /// </param>
    /// <param name="jwtUiLanguageClaimName">
    /// The name of the JWT claim that contains the UI language,
    /// or <c>null</c> to leave unchanged. Defaults to "uiLanguage" when not specified.
    /// </param>
    /// <returns>
    /// The updated <see cref="TokenExchange"/> entity with refreshed data from the server.
    /// </returns>
    /// <remarks>
    /// This method automatically populates the audit "updated by" field using the current
    /// authenticated user from <see cref="Core.Providers.Interfaces.Providers.IAuthenticatedUserProvider"/>.
    /// The update reason is not captured by this method; the audit trail records who made
    /// the change and the resulting state, but not the reason for the change.
    /// When updating application associations, the provided array completely replaces all
    /// existing associations. There is no way to add or remove individual applications
    /// through this method; the caller must always provide the complete desired set.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown if <paramref name="exchangeId"/> is less than or equal to zero.
    /// </exception>
    Task<TokenExchange?> UpdateTokenExchangeAsync(long exchangeId, string? name, string? description, TokenExchangeType? exchangeType, bool? enabled, string? jwksUrl, string? jwtIssuer, string? jwtAudience, int? jwksRetentionHours, string? jwtNationalIdClaimName, long[]? applicationIds, string? jwtPatientNationalIdClaimName = null, string? jwtUiLanguageClaimName = null);

    /// <summary>
    /// Force-refreshes the cached JWKS data for a specific token exchange.
    /// </summary>
    /// <param name="tokenExchangeId">The unique identifier of the token exchange whose JWKS cache should be refreshed.</param>
    /// <returns>True if the cache was successfully invalidated, false otherwise.</returns>
    Task<bool> RefreshJwksCacheAsync(long tokenExchangeId);

    /// <summary>
    /// Permanently deletes a token exchange configuration from the Authorization Service.
    /// </summary>
    /// <param name="tokenExchangeId">The unique identifier of the token exchange to delete.</param>
    /// <returns>
    /// <c>true</c> if the token exchange was successfully deleted; <c>false</c> if not found.
    /// </returns>
    Task<bool> DeleteTokenExchangeAsync(long tokenExchangeId);
}
