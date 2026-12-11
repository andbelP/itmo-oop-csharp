using Mediator;
using Spectre.Console;
using RejectPetitionCommand = Core.Scenarios.RejectPetitionCommand;
using ReviewPetitionResult = Core.Scenarios.ReviewPetitionResult;

namespace Presentation.Console.Scenarios;

public sealed class RejectPetitionScenario(
    ISender sender,
    PetitionSelection petitions,
    IAnsiConsole console) : IScenario
{
    public string Name => "Отклонить петицию";

    public bool IsAvailable(bool sessionOpened) => sessionOpened;

    public async Task<ScenarioResult> RunAsync()
    {
        Guid? id = await petitions.SelectAsync();
        if (id is null)
            return ScenarioResult.Continue;

        ReviewPetitionResult result = await sender.Send(new RejectPetitionCommand(id.Value));
        console.WriteLine(result switch
        {
            ReviewPetitionResult.Success => "Петиция отклонена",
            ReviewPetitionResult.SessionNotOpened => "Сессия не открыта",
            ReviewPetitionResult.NotFound => "Петиция не найдена",
            ReviewPetitionResult.AlreadyReviewed => "Петиция уже рассмотрена",
            _ => throw new InvalidOperationException("Неизвестный результат рассмотрения петиции"),
        });

        return ScenarioResult.Continue;
    }
}
