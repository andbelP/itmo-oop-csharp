using Core.Session;
using Microsoft.Extensions.DependencyInjection;

namespace Core;

public static class CoreRegistration
{
    public static IServiceCollection AddCore(this IServiceCollection services)
    {
        services.AddScoped<CurrentPilotManager>();

        return services;
    }
}
