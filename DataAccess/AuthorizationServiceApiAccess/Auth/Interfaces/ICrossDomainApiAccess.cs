using Directorate.Health.Authorization.Contracts.Responses.Authorization.CrossDomain;

namespace Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Auth.Interfaces;

/// <summary>
/// Provides low-level HTTP API access to cross-domain SSO registration endpoints in the Authorization Service.
/// </summary>
public interface ICrossDomainApiAccess
{
    /// <summary>
    /// Retrieves all cross-domain SSO registrations from the Authorization Service.
    /// </summary>
    /// <returns>An array of all <see cref="CrossDomainRegistrationResponse"/> entities.</returns>
    Task<CrossDomainRegistrationResponse[]> GetRegistrationsAsync();

    /// <summary>
    /// Retrieves a single cross-domain SSO registration by its unique identifier.
    /// </summary>
    /// <param name="registrationId">The unique identifier of the registration to retrieve.</param>
    /// <returns>The <see cref="CrossDomainRegistrationResponse"/> if found, or <c>null</c>.</returns>
    Task<CrossDomainRegistrationResponse?> GetRegistrationAsync(long registrationId);

    /// <summary>
    /// Creates a new cross-domain SSO registration.
    /// </summary>
    /// <param name="tokenExchangeId">The TokenExchange to link.</param>
    /// <param name="applicationId">The target application identifier.</param>
    /// <param name="redirectUri">The HTTPS redirect URI.</param>
    /// <param name="redirectMode">The redirect mode (0 = Redirect, 1 = NewWindow).</param>
    /// <param name="codeTtlSeconds">Time-to-live for the handoff code.</param>
    /// <param name="clockSkewSeconds">Allowed clock skew in seconds.</param>
    /// <param name="enabled">Whether the registration is enabled.</param>
    /// <param name="description">Optional description.</param>
    /// <param name="issuedBy">The user creating this registration.</param>
    /// <returns>The created <see cref="CrossDomainRegistrationResponse"/>.</returns>
    Task<CrossDomainRegistrationResponse?> CreateRegistrationAsync(
        long tokenExchangeId,
        string applicationId,
        string redirectUri,
        int redirectMode,
        int codeTtlSeconds,
        int clockSkewSeconds,
        bool enabled,
        string? description,
        string? issuedBy);

    /// <summary>
    /// Updates an existing cross-domain SSO registration.
    /// </summary>
    /// <param name="registrationId">The ID of the registration to update.</param>
    /// <param name="applicationId">The target application identifier.</param>
    /// <param name="redirectUri">The HTTPS redirect URI.</param>
    /// <param name="redirectMode">The redirect mode.</param>
    /// <param name="codeTtlSeconds">Time-to-live for the handoff code.</param>
    /// <param name="clockSkewSeconds">Allowed clock skew in seconds.</param>
    /// <param name="enabled">Whether the registration is enabled.</param>
    /// <param name="description">Optional description.</param>
    /// <param name="issuedBy">The user updating this registration.</param>
    /// <returns>The updated <see cref="CrossDomainRegistrationResponse"/>.</returns>
    Task<CrossDomainRegistrationResponse?> UpdateRegistrationAsync(
        long registrationId,
        string applicationId,
        string redirectUri,
        int redirectMode,
        int codeTtlSeconds,
        int clockSkewSeconds,
        bool enabled,
        string? description,
        string? issuedBy);

    /// <summary>
    /// Deletes a cross-domain SSO registration by its unique identifier.
    /// </summary>
    /// <param name="registrationId">The ID of the registration to delete.</param>
    /// <returns><c>true</c> if the registration was deleted; <c>false</c> if not found.</returns>
    Task<bool> DeleteRegistrationAsync(long registrationId);
}
