using CompSci.Domain.Infrastructure.Repository;

namespace CompSci.Domain.Injector;

public static class CompSciRepositoryInjector
{
    public static void RegisterDependenciesApiCore(this IServiceCollection services)
    {
        services.AddScoped<IAppConfigRepository, AppConfigRepository>();
        services.AddScoped<IAuditLogRepository, AuditLogRepository>();
        services.AddScoped<IApiUserRepository, ApiUserRepository>();
        services.AddScoped<IApiPermissionRepository, ApiPermissionRepository>();
        services.AddScoped<IApiUserPermissionRepository, ApiUserPermissionRepository>();
        services.AddScoped<IAlertNotifRepository, AlertNotifRepository>();
        
    }
}