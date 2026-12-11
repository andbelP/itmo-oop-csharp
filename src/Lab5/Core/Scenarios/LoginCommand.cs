using Mediator;

namespace Core.Scenarios;

public sealed record LoginCommand(string Login, string Password) : ICommand<LoginResult>;
