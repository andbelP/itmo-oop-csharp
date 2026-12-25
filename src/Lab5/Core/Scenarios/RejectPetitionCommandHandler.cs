using Core.Repositories;
using Mediator;
using CurrentPilotManager = Core.Session.CurrentPilotManager;

namespace Core.Scenarios;

public sealed class RejectPetitionCommandHandler(IPetitionRepository petitions, CurrentPilotManager session)
    : ICommandHandler<RejectPetitionCommand, ReviewPetitionResult>
{
    public ValueTask<ReviewPetitionResult> Handle(RejectPetitionCommand command, CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(ReviewPetition.Handle(petitions, command.PetitionId, session.Pilot, accept: false));
    }
}
