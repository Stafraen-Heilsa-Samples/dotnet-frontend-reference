using System.Net.Http.Json;
using Directorate.Health.Authorization.Contracts.Authorization.Roles;
using Directorate.Health.Authorization.Contracts.Authorization.Users;
using Directorate.Health.Authorization.Contracts.Requests.Authorization.Users;
using Directorate.Health.Authorization.Contracts.Responses.Authorization.Users;
using Directorate.Health.AuthorizationUI.Core.Configuration.Exceptions;
using Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Auth.Interfaces;
using Directorate.Health.Library.HttpExtensions;
using Microsoft.Extensions.Logging;

namespace Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Auth;

/// <inheritdoc />
public class UserApiAccess(
    ILogger<UserApiAccess> logger,
    IHttpClientFactory httpClientFactory)
    : IUserApiAccess
{
    private readonly HttpClient httpClient = httpClientFactory.CreateClient(Constants.HttpClientName);

    /// <inheritdoc />
    public async Task<User[]> GetUsersAsync()
    {
        logger.LogInformation("Getting users");
        var response = await httpClient.GetFromJsonAsync<GetUsersResponse>("api/authorizations/users");
        return response?.Users ?? [];
    }

    /// <inheritdoc />
    public async Task<User[]> SearchUsersAsync(string searchQuery)
    {
        logger.LogInformation("Searching for users given query {SearchQuery}", searchQuery);
        var httpResponse = await this.httpClient.PostAsJsonAsync(
                                                                 "api/authorizations/users/search",
                                                                 new SearchUsersRequest()
                                                                 {
                                                                     Query = searchQuery,
                                                                 });

        await httpResponse.EnsureSuccessAsync();
        var response = await httpResponse.Content.ReadFromJsonAsync<GetUsersResponse>();
        return response?.Users ?? [];
    }

    /// <inheritdoc />
    public async Task<User?> GetUserAsync(long userId)
    {
        logger.LogInformation("Getting user by {UserId}", userId);
        var response = await httpClient.GetFromJsonAsync<GetUsersResponse>($"api/authorizations/user/{userId}");
        return response?.Users?.Length is not > 0 ? null : response.Users[0];
    }

    /// <inheritdoc />
    public async Task<User?> CreateUserAsync(string nationalId, string fullName, string? email, bool enabled, string? issuedBy, UserRole[] roles)
    {
        logger.LogInformation("Creating User with values nationalId={NationalId}, fullName={FullName}, email={Email}, enabled={Enabled}", nationalId, fullName, email, enabled);
        var httpResponse = await this.httpClient.PostAsJsonAsync(
                                                                 "api/authorizations/user/create",
                                                                 new CreateUserRequest()
                                                                 {
                                                                     NationalId = nationalId,
                                                                     FullName = fullName,
                                                                     Email = email,
                                                                     Enabled = enabled,
                                                                     IssuedBy = issuedBy,
                                                                     Roles = roles,
                                                                 });

        await httpResponse.EnsureSuccessAsync();
        var response = await httpResponse.Content.ReadFromJsonAsync<GetUsersResponse>();
        if (response?.Users == null || response.Users.Length == 0)
        {
            throw new ResourceNotFoundException("Unable to create User, no response was returned");
        }

        return response.Users[0];
    }

    /// <inheritdoc />
    public async Task<User?> UpdateUserAsync(long userId, string? nationalId, string? fullName, string? email, bool? enabled, string? issuedBy, UserRole[]? roles)
    {
        logger.LogInformation("Updating User {UserId} with new values nationalId={NationalId}, fullName={FullName}, email={Email}, enabled={Enabled}", userId, nationalId, fullName, email, enabled);
        var httpResponse = await httpClient.PostAsJsonAsync("api/authorizations/user/update",
                                                            new UpdateUserRequest()
                                                            {
                                                                UserId = userId,
                                                                NationalId = nationalId,
                                                                FullName = fullName,
                                                                Email = email,
                                                                Enabled = enabled,
                                                                IssuedBy = issuedBy,
                                                                Roles = roles,
                                                            });

        await httpResponse.EnsureSuccessAsync();
        var response = await httpResponse.Content.ReadFromJsonAsync<GetUsersResponse>();
        if (response?.Users == null || response.Users.Length == 0)
        {
            throw new ResourceNotFoundException("Unable to update User, no response was returned");
        }

        return response.Users[0];
    }

    /// <inheritdoc />
    public async Task<bool> DeleteUserAsync(long userId)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(userId, 0);
        logger.LogInformation("Deleting User {UserId}", userId);
        var httpResponse = await this.httpClient.DeleteAsync($"api/authorizations/user/{userId}");
        if (httpResponse.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return false;
        }

        await httpResponse.EnsureSuccessAsync();
        return true;
    }
}
