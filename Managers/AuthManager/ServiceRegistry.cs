using Digital.Health.Library.DependencyInjection.Abstractions;
using Directorate.Health.AuthorizationUI.Managers.AuthManager.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Directorate.Health.AuthorizationUI.Managers.AuthManager;

/// <inheritdoc />
public class ServiceRegistry : IServiceRegistry
{
    /// <inheritdoc />
    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddTransient<IUserManager, UserManager>();
        services.AddTransient<IRoleManager, RoleManager>();
        services.AddTransient<IApplicationManager, ApplicationManager>();
        services.AddTransient<IInstitutionManager, InstitutionManager>();
        services.AddTransient<ITokenExchangeManager, TokenExchangeManager>();
        services.AddTransient<ICrossDomainManager, CrossDomainManager>();
    }
}
