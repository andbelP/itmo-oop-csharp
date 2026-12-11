using Core.Repositories;
using Mediator;
using CurrentPilotManager = Core.Session.CurrentPilotManager;

namespace Core.Scenarios;

public sealed class AcceptPetitionCommandHandler(IPetitionRepository petitions, CurrentPilotManager session)
    : ICommandHandler<AcceptPetitionCommand, ReviewPetitionResult>
{
    public ValueTask<ReviewPetitionResult> Handle(AcceptPetitionCommand command, CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(ReviewPetition.Handle(petitions, command.PetitionId, session.Pilot, accept: true));
    }
}
