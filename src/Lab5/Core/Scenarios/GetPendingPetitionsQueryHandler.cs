using Core.Repositories;
using Mediator;

namespace Core.Scenarios;

public sealed class GetPendingPetitionsQueryHandler(IPetitionRepository petitions)
    : IQueryHandler<GetPendingPetitionsQuery, IReadOnlyList<PendingPetition>>
{
    public ValueTask<IReadOnlyList<PendingPetition>> Handle(
        GetPendingPetitionsQuery query,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<PendingPetition> pending = petitions.GetPending()
            .Select(petition => new PendingPetition(petition.Id, petition.Author.CallSign, petition.Topic))
            .ToArray();
        return ValueTask.FromResult(pending);
    }
}
