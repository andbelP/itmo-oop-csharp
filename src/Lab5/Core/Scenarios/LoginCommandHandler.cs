using Core.Domain;
using Core.Repositories;
using Core.Session;
using Mediator;

namespace Core.Scenarios;

public sealed class LoginCommandHandler(IPilotRepository pilots, CurrentPilotManager session)
    : ICommandHandler<LoginCommand, LoginResult>
{
    public ValueTask<LoginResult> Handle(LoginCommand command, CancellationToken cancellationToken)
    {
        Pilot? pilot = pilots.FindByCredentials(command.Login, command.Password);
        if (pilot is null)
            return ValueTask.FromResult<LoginResult>(new LoginResult.InvalidCredentials());

        session.Pilot = pilot;
        return ValueTask.FromResult<LoginResult>(new LoginResult.Success(pilot));
    }
}
