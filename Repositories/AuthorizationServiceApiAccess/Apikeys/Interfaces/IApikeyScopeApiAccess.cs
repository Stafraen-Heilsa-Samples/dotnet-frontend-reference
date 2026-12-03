using Directorate.Health.Authorization.Contracts.Apikeys;

namespace Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Apikeys.Interfaces;

/// <summary>
/// Provides low-level HTTP API access to API key scope endpoints in the Authorization Service.
/// Scopes define the permissions that can be assigned to API keys, controlling what operations
/// each key is authorized to perform.
/// </summary>
/// <remarks>
/// Implementations make HTTP calls to the Authorization Service API endpoints under
/// <c>api/apikeys/scope*</c>. Scopes are referenced by ID when assigning them to API keys
/// through <see cref="IApikeyApiAccess"/>. Each scope has a unique name and description
/// that identifies the permission it grants.
/// </remarks>
public interface IApikeyScopeApiAccess
{
    /// <summary>
    /// Retrieves all available scopes from the Authorization Service.
    /// </summary>
    /// <returns>
    /// An array of all <see cref="ScopeType"/> entities in the system. Returns an empty array
    /// if no scopes exist.
    /// </returns>
    /// <remarks>
    /// Calls <c>GET api/apikeys/scopes</c>. The returned scopes are used to populate
    /// dropdown selections when assigning permissions to API keys.
    /// </remarks>
    Task<ScopeType[]> GetScopesAsync();

    /// <summary>
    /// Retrieves a single scope by its unique identifier.
    /// </summary>
    /// <param name="scopeId">The unique identifier of the scope to retrieve.</param>
    /// <returns>
    /// The <see cref="ScopeType"/> entity if found, or <c>null</c> if no scope exists
    /// with the specified ID.
    /// </returns>
    /// <remarks>
    /// Calls <c>GET api/apikeys/scope/{scopeId}</c>.
    /// </remarks>
    Task<ScopeType?> GetScopeAsync(long scopeId);

    /// <summary>
    /// Creates new scopes and updates existing scopes in a single operation.
    /// </summary>
    /// <param name="scopesToCreate">
    /// Array of new <see cref="ScopeType"/> entities to create. These should have no ID
    /// or an ID of 0.
    /// </param>
    /// <param name="scopesToUpdate">
    /// Array of existing <see cref="ScopeType"/> entities to update. These must have valid IDs.
    /// </param>
    /// <param name="issuedBy">
    /// The identifier of the user performing this operation, typically the current
    /// user's national ID for audit purposes.
    /// </param>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// <remarks>
    /// Calls <c>POST api/apikeys/scope/upsert</c>. If both arrays are empty,
    /// no API call is made. This method does not return the created/updated scopes;
    /// call <see cref="GetScopesAsync"/> afterward to retrieve the current state.
    /// </remarks>
    Task UpsertScopesAsync(ScopeType[] scopesToCreate, ScopeType[] scopesToUpdate, string? issuedBy);
}
