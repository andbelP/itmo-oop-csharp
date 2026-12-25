using Core.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.InMemory;

public static class InMemoryStorageRegistration
{
    public static IServiceCollection AddInMemoryStorage(this IServiceCollection services)
    {
        services.AddSingleton<IPilotRepository, InMemoryPilotRepository>();
        services.AddSingleton<IPetitionRepository, InMemoryPetitionRepository>();

        return services;
    }
}
