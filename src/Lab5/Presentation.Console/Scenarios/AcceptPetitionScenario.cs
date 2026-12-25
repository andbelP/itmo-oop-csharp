using Mediator;
using Spectre.Console;
using AcceptPetitionCommand = Core.Scenarios.AcceptPetitionCommand;
using ReviewPetitionResult = Core.Scenarios.ReviewPetitionResult;

namespace Presentation.Console.Scenarios;

public sealed class AcceptPetitionScenario(
    ISender sender,
    PetitionSelection petitions,
    IAnsiConsole console) : IScenario
{
    public string Name => "Принять петицию";

    public bool IsAvailable(bool sessionOpened) => sessionOpened;

    public async Task<ScenarioResult> RunAsync()
    {
        Guid? id = await petitions.SelectAsync();
        if (id is null)
            return ScenarioResult.Continue;

        ReviewPetitionResult result = await sender.Send(new AcceptPetitionCommand(id.Value));
        console.WriteLine(result switch
        {
            ReviewPetitionResult.Success => "Петиция принята",
            ReviewPetitionResult.SessionNotOpened => "Сессия не открыта",
            ReviewPetitionResult.NotFound => "Петиция не найдена",
            ReviewPetitionResult.AlreadyReviewed => "Петиция уже рассмотрена",
            ReviewPetitionResult.OwnPetition => "Нельзя одобрить собственную петицию",
            _ => throw new InvalidOperationException("Неизвестный результат рассмотрения петиции"),
        });

        return ScenarioResult.Continue;
    }
}
