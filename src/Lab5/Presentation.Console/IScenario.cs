namespace Presentation.Console;

public interface IScenario
{
    string Name { get; }

    bool IsAvailable(bool sessionOpened);

    Task<ScenarioResult> RunAsync();
}
