using Core.Domain;
using Core.Repositories;
using Mediator;

namespace Core.Scenarios;

public sealed class GetSummaryQueryHandler(IPetitionRepository petitions) : IQueryHandler<GetSummaryQuery, Summary>
{
    public ValueTask<Summary> Handle(GetSummaryQuery query, CancellationToken cancellationToken)
    {
        IReadOnlyList<Petition> all = petitions.GetAll();
        int accepted = 0;
        int rejected = 0;
        int pending = 0;

        foreach (Petition petition in all)
        {
            switch (petition.Status)
            {
                case PetitionStatus.Accepted:
                    accepted++;
                    break;
                case PetitionStatus.Rejected:
                    rejected++;
                    break;
                case PetitionStatus.Pending:
                    pending++;
                    break;
            }
        }

        return ValueTask.FromResult(new Summary(all.Count, accepted, rejected, pending));
    }
}
