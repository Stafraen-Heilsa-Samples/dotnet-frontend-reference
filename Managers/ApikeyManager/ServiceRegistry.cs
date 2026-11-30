using Digital.Health.Library.DependencyInjection.Abstractions;
using Directorate.Health.AuthorizationUI.Managers.ApikeyManager.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Directorate.Health.AuthorizationUI.Managers.ApikeyManager;

/// <inheritdoc />
public class ServiceRegistry : IServiceRegistry
{
    /// <inheritdoc />
    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddTransient<IApikeySearchManager, ApikeySearchManager>();
        services.AddTransient<IApikeyEditorManager, ApikeyEditorManager>();
        services.AddTransient<IApikeyScopeManager, ApikeyScopeManager>();
        services.AddTransient<IApikeySettingManager, ApikeySettingManager>();
    }
}
