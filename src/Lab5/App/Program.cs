using Core;
using Infrastructure.InMemory;
using Microsoft.Extensions.DependencyInjection;
using Presentation.Console;

var services = new ServiceCollection();
services.AddCore().AddInMemoryStorage().AddConsoleUi();

services.AddMediator(options => options.ServiceLifetime = ServiceLifetime.Scoped);

using ServiceProvider provider = services.BuildServiceProvider(new ServiceProviderOptions
{
    ValidateScopes = true,
    ValidateOnBuild = true,
});

using IServiceScope terminal = provider.CreateScope();
await terminal.ServiceProvider.GetRequiredService<ScenarioRunner>().RunAsync();
