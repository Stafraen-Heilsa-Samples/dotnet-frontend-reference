using Digital.Health.Library.DependencyInjection.Abstractions;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Directorate.Health.AuthorizationUI.Pages.Apikeys;

/// <inheritdoc />
public class ServiceRegistry : IServiceRegistry
{
    /// <inheritdoc />
    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddValidatorsFromAssemblyContaining<ServiceRegistry>();
    }
}
