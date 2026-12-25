using Mediator;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;
using LoginCommand = Core.Scenarios.LoginCommand;
using LoginResult = Core.Scenarios.LoginResult;

namespace Presentation.Console.Scenarios;

public sealed class LoginScenario(IServiceScopeFactory scopeFactory, IAnsiConsole console) : IScenario
{
    public string Name => "Войти";

    public bool IsAvailable(bool sessionOpened) => !sessionOpened;

    public async Task<ScenarioResult> RunAsync()
    {
        using IServiceScope session = scopeFactory.CreateScope();
        string login = console.Prompt(new TextPrompt<string>("Логин:").AllowEmpty());
        string password = console.Prompt(new TextPrompt<string>("Пароль:").Secret().AllowEmpty());
        ISender sender = session.ServiceProvider.GetRequiredService<ISender>();
        LoginResult result = await sender.Send(new LoginCommand(login, password));

        switch (result)
        {
            case LoginResult.Success success:
                console.WriteLine($"Добро пожаловать, {success.Pilot.CallSign}");
                await session.ServiceProvider.GetRequiredService<ScenarioRunner>().RunAsync();
                break;
            case LoginResult.InvalidCredentials:
                console.WriteLine("Неверный логин или пароль");
                break;
            default:
                throw new InvalidOperationException("Неизвестный результат входа");
        }

        return ScenarioResult.Continue;
    }
}
