using Directorate.Health.Library.HealthChecks.HealthChecks;
using Microsoft.Extensions.Caching.Memory;

namespace Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.HealthChecks;

/// <inheritdoc />
public class AuthorizationApiHealthCheck(
    IHttpClientFactory httpClientFactory,
    IMemoryCache cache)
    : BaseApiIsAliveCheck(Constants.HttpClientName, httpClientFactory, cache);
