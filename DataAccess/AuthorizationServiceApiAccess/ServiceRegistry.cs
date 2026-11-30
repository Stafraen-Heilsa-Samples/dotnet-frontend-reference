using Digital.Health.Library.DependencyInjection.Abstractions;
using Directorate.Health.AuthorizationUI.Core.Configuration;
using Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Apikeys;
using Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Apikeys.Interfaces;
using Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Auth;
using Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.Auth.Interfaces;
using Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess.HealthChecks;
using Directorate.Health.Library.AspMiddleware.HttpClient;
using Directorate.Health.Library.HttpExtensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Directorate.Health.AuthorizationUI.DataAccess.AuthorizationServiceApiAccess;

/// <inheritdoc />
public class ServiceRegistry : IServiceRegistry
{
    /// <inheritdoc />
    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddHealthChecks().AddCheck<AuthorizationApiHealthCheck>(nameof(AuthorizationApiHealthCheck), tags: [Library.HealthChecks.Constants.ReadyTag]);

        services.Configure<AuthorizationServiceConfiguration>(configuration.GetSection(AuthorizationServiceConfiguration.SectionName));

        services.AddTransient<IApikeyApiAccess, ApikeyApiAccess>();
        services.AddTransient<IApikeyScopeApiAccess, ApikeyScopeApiAccess>();
        services.AddTransient<IApikeySettingsApiAccess, ApikeySettingsApiAccess>();

        services.AddTransient<IUserApiAccess, UserApiAccess>();
        services.AddTransient<IRoleApiAccess, RoleApiAccess>();
        services.AddTransient<IApplicationApiAccess, ApplicationApiAccess>();
        services.AddTransient<IInstitutionApiAccess, InstitutionApiAccess>();
        services.AddTransient<ITokenExchangeApiAccess, TokenExchangeApiAccess>();
        services.AddTransient<ICrossDomainApiAccess, CrossDomainApiAccess>();

        services.AddHttpClientWithPropagation(
                                              Constants.HttpClientName,
                                              (provider, client) =>
                                              {
                                                  var config = provider.GetService<IOptions<AuthorizationServiceConfiguration>>()?.Value;
                                                  if (config == null)
                                                  {
                                                      throw new InvalidOperationException("Could not locate the Authorization service API configuration");
                                                  }

                                                  // Ensure that base address has a trailing forward slash
                                                  var baseAddress = config.BaseAddress.Trim();
                                                  client.BaseAddress = new Uri(baseAddress.EndsWith('/') ? baseAddress : $"{baseAddress}/");

                                                  client.Timeout = TimeSpan.FromSeconds(config.TimeoutSec);
                                                  if (!string.IsNullOrWhiteSpace(config.Authorization))
                                                  {
                                                      client.DefaultRequestHeaders.Add("Authorization", config.Authorization);
                                                  }
                                              })
                .AddRetryHandling();
    }
}
