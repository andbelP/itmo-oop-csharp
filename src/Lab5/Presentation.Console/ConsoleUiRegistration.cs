using Microsoft.Extensions.DependencyInjection;
using Presentation.Console.Scenarios;
using Spectre.Console;

namespace Presentation.Console;

public static class ConsoleUiRegistration
{
    public static IServiceCollection AddConsoleUi(this IServiceCollection services)
    {
        services.AddSingleton<IAnsiConsole>(AnsiConsole.Console);
        services.AddScoped<ScenarioRunner>();
        services.AddScoped<PetitionSelection>();
        services.AddScoped<IScenario, LoginScenario>();
        services.AddScoped<IScenario, OpenPetitionScenario>();
        services.AddScoped<IScenario, ShowPendingPetitionsScenario>();
        services.AddScoped<IScenario, AcceptPetitionScenario>();
        services.AddScoped<IScenario, RejectPetitionScenario>();
        services.AddScoped<IScenario, LogoutScenario>();
        services.AddScoped<IScenario, FinishScenario>();
        return services;
    }
}
