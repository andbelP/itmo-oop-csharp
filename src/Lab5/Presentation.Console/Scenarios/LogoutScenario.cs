namespace Presentation.Console.Scenarios;

public sealed class LogoutScenario : IScenario
{
    public string Name => "Выйти";

    public bool IsAvailable(bool sessionOpened) => sessionOpened;

    public Task<ScenarioResult> RunAsync() => Task.FromResult(ScenarioResult.Exit);
}
