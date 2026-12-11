namespace Presentation.Console.Scenarios;

public sealed class ShowPendingPetitionsScenario(PetitionSelection petitions) : IScenario
{
    public string Name => "Показать ожидающие петиции";

    public bool IsAvailable(bool sessionOpened) => sessionOpened;

    public async Task<ScenarioResult> RunAsync()
    {
        await petitions.ShowAsync();
        return ScenarioResult.Continue;
    }
}
