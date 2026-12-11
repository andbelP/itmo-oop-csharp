using Mediator;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;
using GetSummaryQuery = Core.Scenarios.GetSummaryQuery;
using Summary = Core.Scenarios.Summary;

namespace Presentation.Console.Scenarios;

public sealed class FinishScenario(IServiceScopeFactory scopeFactory, IAnsiConsole console) : IScenario
{
    public string Name => "Завершить работу";

    public bool IsAvailable(bool sessionOpened) => !sessionOpened;

    public async Task<ScenarioResult> RunAsync()
    {
        using IServiceScope scope = scopeFactory.CreateScope();
        Summary summary = await scope.ServiceProvider.GetRequiredService<ISender>().Send(new GetSummaryQuery());
        console.WriteLine($"Открыто всего: {summary.Opened}");
        console.WriteLine($"Принято: {summary.Accepted}");
        console.WriteLine($"Отклонено: {summary.Rejected}");
        console.WriteLine($"Ожидает рассмотрения: {summary.Pending}");
        return ScenarioResult.Exit;
    }
}
