using Directorate.Health.Authorization.Contracts.Responses.Authorization.CrossDomain;

namespace Directorate.Health.AuthorizationUI.Managers.AuthManager.Interfaces;

/// <summary>
/// Provides business logic operations for managing cross-domain SSO registrations in the Authorization UI.
/// </summary>
public interface ICrossDomainManager
{
    /// <summary>
    /// Retrieves all cross-domain SSO registrations.
    /// </summary>
    /// <returns>An array of all <see cref="CrossDomainRegistrationResponse"/> entities.</returns>
    Task<CrossDomainRegistrationResponse[]> GetRegistrationsAsync();

    /// <summary>
    /// Retrieves a single cross-domain SSO registration by its unique identifier.
    /// </summary>
    /// <param name="registrationId">The unique identifier of the registration.</param>
    /// <returns>The registration if found, or <c>null</c>.</returns>
    Task<CrossDomainRegistrationResponse?> GetRegistrationAsync(long registrationId);

    /// <summary>
    /// Creates a new cross-domain SSO registration.
    /// </summary>
    /// <param name="tokenExchangeId">The TokenExchange to link.</param>
    /// <param name="applicationId">The target application identifier.</param>
    /// <param name="redirectUri">The HTTPS redirect URI.</param>
    /// <param name="redirectMode">The redirect mode.</param>
    /// <param name="codeTtlSeconds">Time-to-live for the handoff code.</param>
    /// <param name="clockSkewSeconds">Allowed clock skew in seconds.</param>
    /// <param name="enabled">Whether the registration is enabled.</param>
    /// <param name="description">Optional description.</param>
    /// <returns>The created registration.</returns>
    Task<CrossDomainRegistrationResponse?> CreateRegistrationAsync(
        long tokenExchangeId,
        string applicationId,
        string redirectUri,
        int redirectMode,
        int codeTtlSeconds,
        int clockSkewSeconds,
        bool enabled,
        string? description);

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
    /// <returns>The updated registration.</returns>
    Task<CrossDomainRegistrationResponse?> UpdateRegistrationAsync(
        long registrationId,
        string applicationId,
        string redirectUri,
        int redirectMode,
        int codeTtlSeconds,
        int clockSkewSeconds,
        bool enabled,
        string? description);

    /// <summary>
    /// Deletes a cross-domain SSO registration.
    /// </summary>
    /// <param name="registrationId">The ID of the registration to delete.</param>
    /// <returns><c>true</c> if deleted; <c>false</c> if not found.</returns>
    Task<bool> DeleteRegistrationAsync(long registrationId);
}
