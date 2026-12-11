using Core.Repositories;
using Mediator;
using Petition = Core.Domain.Petition;

namespace Core.Scenarios;

public sealed class GetPendingPetitionsQueryHandler(IPetitionRepository petitions)
    : IQueryHandler<GetPendingPetitionsQuery, IReadOnlyList<Petition>>
{
    public ValueTask<IReadOnlyList<Petition>> Handle(
        GetPendingPetitionsQuery query,
        CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(petitions.GetPending());
    }
}
