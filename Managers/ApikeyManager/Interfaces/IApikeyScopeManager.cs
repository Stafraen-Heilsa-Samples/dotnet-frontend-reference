using Directorate.Health.Authorization.Contracts.Apikeys;

namespace Directorate.Health.AuthorizationUI.Managers.ApikeyManager.Interfaces;

/// <summary>
/// Provides business logic operations for managing API key scopes in the Authorization UI.
/// Scopes define the permissions that can be assigned to API keys, controlling what operations
/// each key is authorized to perform.
/// </summary>
/// <remarks>
/// Implementations coordinate with the Repositories layer through
/// <see cref="DataAccess.AuthorizationServiceApiAccess.Apikeys.Interfaces.IApikeyScopeApiAccess"/>
/// and automatically populate audit fields (IssuedBy) using the current authenticated user.
/// Scopes are referenced by ID when assigning them to API keys.
/// </remarks>
public interface IApikeyScopeManager
{
    /// <summary>
    /// Retrieves all available scopes from the Authorization Service.
    /// </summary>
    /// <returns>
    /// An array of all <see cref="ScopeType"/> entities in the system. Returns an empty array
    /// if no scopes exist.
    /// </returns>
    /// <remarks>
    /// The returned scopes are used to populate dropdown selections when assigning
    /// permissions to API keys in the UI.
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
    Task<ScopeType?> GetScopeAsync(long scopeId);

    /// <summary>
    /// Creates new scopes and updates existing scopes in a single operation.
    /// </summary>
    /// <param name="editScopes">
    /// Array of existing <see cref="ScopeType"/> entities to update. These must have valid IDs.
    /// </param>
    /// <param name="newScopes">
    /// Array of new <see cref="ScopeType"/> entities to create. These should have no ID
    /// or an ID of 0.
    /// </param>
    /// <returns>
    /// The complete array of scopes after the operation, or <c>null</c> if the operation fails.
    /// </returns>
    /// <remarks>
    /// The IssuedBy field is automatically populated from the current authenticated user.
    /// After the upsert operation, the method retrieves and returns the current state of all scopes.
    /// </remarks>
    Task<ScopeType[]?> UpsertScopesAsync(ScopeType[] editScopes, ScopeType[] newScopes);
}
