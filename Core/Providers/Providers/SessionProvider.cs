using Directorate.Health.AuthorizationUI.Core.Providers.Interfaces.Providers;
using Microsoft.AspNetCore.Http;

namespace Directorate.Health.AuthorizationUI.Core.Providers.Providers;

/// <inheritdoc />
public class SessionProvider(IHttpContextAccessor httpContextAccessor)
    : ISessionProvider
{
    /// <inheritdoc />
    public string SessionId
    {
        get
        {
            try
            {
                return httpContextAccessor.HttpContext?.Session?.Id ?? string.Empty;
            }
            catch (InvalidOperationException)
            {
                // when no session is active we do not want to throw an error
                return string.Empty;
            }
        }
    }

    /// <inheritdoc />
    public TEntity? Get<TEntity>()
        where TEntity : class
    {
        var val = httpContextAccessor.HttpContext?.Session.GetString(typeof(TEntity).FullName!);
        return string.IsNullOrWhiteSpace(val) ? null : System.Text.Json.JsonSerializer.Deserialize<TEntity>(val);
    }

    /// <inheritdoc />
    public void Set<TEntity>(TEntity entity)
        where TEntity : class
    {
        httpContextAccessor.HttpContext?.Session.SetString(typeof(TEntity).FullName!, System.Text.Json.JsonSerializer.Serialize(entity));
    }

    /// <inheritdoc />
    public bool TryGet<TEntity>(out TEntity? entity)
        where TEntity : class
    {
        entity = Get<TEntity>();
        return entity != null;
    }

    /// <inheritdoc />
    public void Remove<TEntity>()
        where TEntity : class
    {
        var fullName = typeof(TEntity).FullName;
        if (fullName != null)
        {
            httpContextAccessor.HttpContext?.Session.Remove(fullName);
        }
    }
}
