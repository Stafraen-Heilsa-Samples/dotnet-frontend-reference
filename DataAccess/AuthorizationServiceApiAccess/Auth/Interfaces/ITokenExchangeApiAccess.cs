using Directorate.Health.Authorization.Contracts.Authorization.Tokens;

namespace Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Auth.Interfaces;

/// <summary>
/// Provides low-level HTTP API access to token exchange endpoints in the Authorization Service.
/// Token exchanges define trusted external identity providers that can exchange their tokens
/// for Authorization Service tokens, enabling federated authentication scenarios.
/// </summary>
/// <remarks>
/// Implementations make HTTP calls to the Authorization Service API endpoints under
/// <c>api/authorizations/tokens</c>. Token exchanges are used to configure trust relationships
/// with external identity providers, specifying how their JWT tokens should be validated
/// (via JWKS URLs) and which claim contains the user's national ID for identity mapping.
/// Each token exchange can be associated with specific applications to control which
/// systems accept tokens from that provider.
/// </remarks>
public interface ITokenExchangeApiAccess
{
    /// <summary>
    /// Retrieves all token exchange configurations from the Authorization Service.
    /// </summary>
    /// <returns>
    /// An array of all <see cref="TokenExchange"/> entities in the system. Returns an empty array
    /// if no token exchanges exist.
    /// </returns>
    /// <remarks>
    /// Calls <c>GET api/authorizations/tokens</c>. The returned token exchanges include their
    /// associated application IDs and all configuration properties such as JWKS URL, issuer,
    /// and claim mappings.
    /// </remarks>
    Task<TokenExchange[]> GetTokenExchangesAsync();

    /// <summary>
    /// Retrieves a single token exchange configuration by its unique identifier.
    /// </summary>
    /// <param name="tokenExchangeId">The unique identifier of the token exchange to retrieve.</param>
    /// <returns>
    /// The <see cref="TokenExchange"/> entity if found, or <c>null</c> if no token exchange exists
    /// with the specified ID.
    /// </returns>
    /// <remarks>
    /// Calls <c>GET api/authorizations/tokens/{tokenExchangeId}</c>. The returned token exchange
    /// includes all configuration properties and associated application IDs.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown if <paramref name="tokenExchangeId"/> is less than or equal to zero.
    /// </exception>
    Task<TokenExchange?> GetTokenExchangeAsync(long tokenExchangeId);

    /// <summary>
    /// Updates an existing token exchange configuration in the Authorization Service.
    /// Only non-null parameters are included in the update request.
    /// </summary>
    /// <param name="tokenExchangeId">The unique identifier of the token exchange to update.</param>
    /// <param name="name">
    /// The new display name for the token exchange, or <c>null</c> to leave unchanged.
    /// </param>
    /// <param name="description">
    /// The new description, or <c>null</c> to leave unchanged.
    /// </param>
    /// <param name="exchangeType">
    /// The new exchange type defining how tokens are processed, or <c>null</c> to leave unchanged.
    /// </param>
    /// <param name="jwksUrl">
    /// The URL to the JSON Web Key Set (JWKS) endpoint for validating tokens from this provider,
    /// or <c>null</c> to leave unchanged. The JWKS contains the public keys used to verify
    /// token signatures.
    /// </param>
    /// <param name="jwksRetentionHours">
    /// The number of hours to cache the JWKS before refreshing, or <c>null</c> to leave unchanged.
    /// Lower values provide faster key rotation response but increase load on the JWKS endpoint.
    /// </param>
    /// <param name="jwtNationalIdClaimName">
    /// The name of the JWT claim that contains the user's national ID (kennitala),
    /// or <c>null</c> to leave unchanged. This claim is used to map the external identity
    /// to a user in the Authorization Service.
    /// </param>
    /// <param name="jwtIssuer">
    /// The expected issuer (iss) claim value in tokens from this provider,
    /// or <c>null</c> to leave unchanged. Tokens with a different issuer will be rejected.
    /// </param>
    /// <param name="jwtAudience">
    /// The expected audience (aud) claim value in tokens from this provider,
    /// or <c>null</c> to leave unchanged. Tokens with a different audience will be rejected.
    /// </param>
    /// <param name="enabled">
    /// The new enabled state, or <c>null</c> to leave unchanged.
    /// Disabled token exchanges will not accept any token exchange requests.
    /// </param>
    /// <param name="updatedBy">
    /// The identifier of the user making this update, typically the current user's national ID
    /// for audit purposes.
    /// </param>
    /// <param name="updateReason">
    /// A description of why this update is being made, for audit purposes,
    /// or <c>null</c> if not provided.
    /// </param>
    /// <param name="applicationIds">
    /// The complete set of application IDs that should accept tokens from this provider,
    /// or <c>null</c> to leave unchanged. When provided, this replaces all existing
    /// application associations.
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
    /// Calls <c>POST api/authorizations/tokens</c>. Only non-null parameters are included
    /// in the update request. Application ID updates are all-or-nothing; passing an array
    /// replaces all existing associations.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown if <paramref name="tokenExchangeId"/> is less than or equal to zero.
    /// </exception>
    /// <exception cref="Core.Configuration.Exceptions.ResourceNotFoundException">
    /// Thrown if the API does not return the updated token exchange, indicating the token exchange
    /// was not found or a system error occurred.
    /// </exception>
    Task<TokenExchange?> UpdateTokenExchangeAsync(long tokenExchangeId,
                                                  string? name = null,
                                                  string? description = null,
                                                  TokenExchangeType? exchangeType = null,
                                                  string? jwksUrl = null,
                                                  int? jwksRetentionHours = null,
                                                  string? jwtNationalIdClaimName = null,
                                                  string? jwtIssuer = null,
                                                  string? jwtAudience = null,
                                                  bool? enabled = null,
                                                  string? updatedBy = null,
                                                  string? updateReason = null,
                                                  long[]? applicationIds = null,
                                                  string? jwtPatientNationalIdClaimName = null,
                                                  string? jwtUiLanguageClaimName = null);

    /// <summary>
    /// Creates a new token exchange configuration in the Authorization Service.
    /// The new token exchange is created in an enabled state by default.
    /// </summary>
    /// <param name="name">
    /// The display name for the token exchange. This is required and must not be null or whitespace.
    /// The name should be descriptive enough to identify the external identity provider.
    /// </param>
    /// <param name="exchangeType">
    /// The type of token exchange, which determines how tokens from this provider are processed
    /// and validated. Different exchange types may require different combinations of the other
    /// parameters (such as JWKS URL and issuer) to be valid.
    /// </param>
    /// <param name="description">
    /// An optional description providing additional context about the token exchange configuration,
    /// such as the purpose of the integration or the external system it connects to.
    /// </param>
    /// <param name="jwksUrl">
    /// The URL to the JSON Web Key Set (JWKS) endpoint for validating tokens from this provider.
    /// The JWKS contains the public keys used to verify token signatures. This should be an HTTPS
    /// URL pointing to a well-known JWKS endpoint. If not provided, token signature validation
    /// may not be possible depending on the exchange type.
    /// </param>
    /// <param name="jwksRetentionHours">
    /// The number of hours to cache the JWKS before refreshing from the endpoint. Lower values
    /// provide faster response to key rotation but increase load on the JWKS endpoint. Higher
    /// values reduce network calls but risk using stale signing keys if the provider rotates
    /// keys frequently. A typical value is 24 hours.
    /// </param>
    /// <param name="jwtNationalIdClaimName">
    /// The name of the JWT claim that contains the user's national ID (kennitala). This claim
    /// is used to map the external identity to a user in the Authorization Service. Common values
    /// include "nationalId", "kennitala", or "sub" depending on the identity provider's token format.
    /// </param>
    /// <param name="jwtIssuer">
    /// The expected issuer (iss) claim value in tokens from this provider. Tokens with a different
    /// issuer will be rejected during validation. This should match exactly the issuer value
    /// that the external identity provider includes in its tokens.
    /// </param>
    /// <param name="jwtAudience">
    /// The expected audience (aud) claim value in tokens from this provider. Tokens with a different
    /// audience will be rejected during validation.
    /// </param>
    /// <param name="createdBy">
    /// The identifier of the user creating this token exchange, typically the current user's
    /// national ID or username for audit purposes. This is stored in the audit trail.
    /// </param>
    /// <param name="applicationIds">
    /// The set of application IDs that should accept tokens from this provider. This defines
    /// which applications in the system will honor token exchanges from this identity provider.
    /// Pass an empty array to create the token exchange without any application associations,
    /// or <c>null</c> which is treated the same as an empty array.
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
    /// configuration properties, or <c>null</c> if creation failed unexpectedly.
    /// </returns>
    /// <remarks>
    /// Calls <c>POST api/authorizations/tokens</c> without an ID to create a new token exchange.
    /// The new token exchange is always created in an enabled state. The <paramref name="jwksUrl"/>,
    /// <paramref name="jwtIssuer"/>, and <paramref name="jwtNationalIdClaimName"/> parameters work
    /// together to define how tokens are validated and mapped: the JWKS URL provides the signing
    /// keys, the issuer validates the token source, and the national ID claim name identifies
    /// which claim contains the user's identity for mapping to local users.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// Thrown if <paramref name="name"/> is null or whitespace.
    /// </exception>
    /// <exception cref="Core.Configuration.Exceptions.ResourceNotFoundException">
    /// Thrown if the API does not return the created token exchange, indicating a system error occurred.
    /// </exception>
    Task<TokenExchange?> CreateTokenExchangeAsync(string name,
                                                  TokenExchangeType exchangeType,
                                                  string? description = null,
                                                  string? jwksUrl = null,
                                                  int? jwksRetentionHours = null,
                                                  string? jwtNationalIdClaimName = null,
                                                  string? jwtIssuer = null,
                                                  string? jwtAudience = null,
                                                  string? createdBy = null,
                                                  long[]? applicationIds = null,
                                                  string? jwtPatientNationalIdClaimName = null,
                                                  string? jwtUiLanguageClaimName = null);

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
    /// <remarks>
    /// Calls <c>DELETE api/authorizations/tokens/{tokenExchangeId}</c>. This action permanently
    /// removes the token exchange and all associated application mappings. This action cannot be undone.
    /// </remarks>
    Task<bool> DeleteTokenExchangeAsync(long tokenExchangeId);
}
