using Spectre.Console;
using CurrentPilotManager = Core.Session.CurrentPilotManager;

namespace Presentation.Console;

public sealed class ScenarioRunner(
    IEnumerable<IScenario> scenarios,
    CurrentPilotManager session,
    IAnsiConsole console)
{
    public async Task RunAsync()
    {
        while (true)
        {
            IScenario scenario = console.Prompt(new SelectionPrompt<IScenario>()
                .Title("Moon Mining Inc.")
                .UseConverter(item => item.Name)
                .AddChoices(scenarios.Where(item => item.IsAvailable(session.Pilot is not null))));

            if (await scenario.RunAsync() == ScenarioResult.Exit)
                return;
        }
    }
}
