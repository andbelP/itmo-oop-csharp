using Core.Repositories;
using Petition = Core.Domain.Petition;
using PetitionStatus = Core.Domain.PetitionStatus;

namespace Infrastructure.InMemory;

public sealed class InMemoryPetitionRepository : IPetitionRepository
{
    private readonly Dictionary<Guid, Petition> _petitions = [];

    public void Add(Petition petition)
    {
        _petitions.Add(petition.Id, petition);
    }

    public Petition? FindById(Guid petitionId)
    {
        return _petitions.GetValueOrDefault(petitionId);
    }

    public void Update(Petition petition)
    {
        _petitions[petition.Id] = petition;
    }

    public IReadOnlyList<Petition> GetPending()
    {
        return _petitions.Values.Where(petition => petition.Status == PetitionStatus.Pending).ToArray();
    }

    public IReadOnlyList<Petition> GetAll()
    {
        return _petitions.Values.ToArray();
    }
}
