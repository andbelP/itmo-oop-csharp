using Core.Repositories;
using Mediator;
using CurrentPilotManager = Core.Session.CurrentPilotManager;
using Petition = Core.Domain.Petition;

namespace Core.Scenarios;

public sealed class OpenPetitionCommandHandler(IPetitionRepository petitions, CurrentPilotManager session)
    : ICommandHandler<OpenPetitionCommand, OpenPetitionResult>
{
    public ValueTask<OpenPetitionResult> Handle(OpenPetitionCommand command, CancellationToken cancellationToken)
    {
        if (session.Pilot is not { } author)
            return ValueTask.FromResult<OpenPetitionResult>(new OpenPetitionResult.SessionNotOpened());

        if (string.IsNullOrWhiteSpace(command.Topic))
            return ValueTask.FromResult<OpenPetitionResult>(new OpenPetitionResult.EmptyTopic());

        var petition = new Petition(Guid.NewGuid(), author, command.Topic);
        petitions.Add(petition);
        return ValueTask.FromResult<OpenPetitionResult>(new OpenPetitionResult.Success(petition));
    }
}
