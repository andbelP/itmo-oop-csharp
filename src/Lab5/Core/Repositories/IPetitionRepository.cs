using Petition = Core.Domain.Petition;

namespace Core.Repositories;

public interface IPetitionRepository
{
    void Add(Petition petition);

    Petition? FindById(Guid petitionId);

    void Update(Petition petition);

    IReadOnlyList<Petition> GetPending();

    IReadOnlyList<Petition> GetAll();
}
