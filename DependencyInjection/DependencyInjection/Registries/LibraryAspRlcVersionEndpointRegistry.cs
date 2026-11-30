using Digital.Health.Library.DependencyInjection.Abstractions;
using Directorate.Health.Library.AspRlc.VersionEndpoint;
using Directorate.Health.Library.AspRlc.VersionEndpoint.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Directorate.Health.AuthorizationUI.DependencyInjection.Registries;

/// <inheritdoc />
public class LibraryAspRlcVersionEndpointRegistry : IServiceRegistry
{
    /// <inheritdoc />
    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddTransient<IVersionInfo, VersionInfo>();
    }
}
