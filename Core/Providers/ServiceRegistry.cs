using System.Diagnostics.CodeAnalysis;
using Digital.Health.Library.DependencyInjection.Abstractions;
using Directorate.Health.AuthorizationUI.Core.Providers.Interfaces.Providers;
using Directorate.Health.AuthorizationUI.Core.Providers.Providers;
using Directorate.Health.Library.StandardProviders.Interfaces.Providers;
using Directorate.Health.Library.StandardProviders.Interfaces.Transformers;
using Directorate.Health.Library.StandardProviders.Providers;
using Directorate.Health.Library.StandardProviders.Transformers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Directorate.Health.AuthorizationUI.Core.Providers;

/// <inheritdoc />
[ExcludeFromCodeCoverage]
public class ServiceRegistry : IServiceRegistry
{
    /// <inheritdoc />
    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddTransient<IDateDisplayTransformer, DateDisplayTransformer>();
        services.AddTransient<IDateTransformer, DateTransformer>();
        services.AddTransient<ISessionProvider, SessionProvider>();
        services.AddTransient<IApikeyMaskingProvider, ApikeyMaskingProvider>();
        services.AddTransient<IAuthenticatedUserProvider, AuthenticatedUserProvider>();
    }
}
