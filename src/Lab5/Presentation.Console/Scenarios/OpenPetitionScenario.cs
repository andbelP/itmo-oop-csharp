using Mediator;
using Spectre.Console;
using OpenPetitionCommand = Core.Scenarios.OpenPetitionCommand;
using OpenPetitionResult = Core.Scenarios.OpenPetitionResult;

namespace Presentation.Console.Scenarios;

public sealed class OpenPetitionScenario(ISender sender, IAnsiConsole console) : IScenario
{
    public string Name => "Открыть петицию";

    public bool IsAvailable(bool sessionOpened) => sessionOpened;

    public async Task<ScenarioResult> RunAsync()
    {
        string topic = console.Prompt(new TextPrompt<string>("Тема петиции:").AllowEmpty());
        OpenPetitionResult result = await sender.Send(new OpenPetitionCommand(topic));
        console.WriteLine(result switch
        {
            OpenPetitionResult.Success => "Петиция открыта",
            OpenPetitionResult.SessionNotOpened => "Сессия не открыта",
            OpenPetitionResult.EmptyTopic => "Тема петиции пуста",
            _ => throw new InvalidOperationException("Неизвестный результат открытия петиции"),
        });

        return ScenarioResult.Continue;
    }
}
