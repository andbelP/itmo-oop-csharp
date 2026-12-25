using IPilotRepository = Core.Repositories.IPilotRepository;
using Pilot = Core.Domain.Pilot;

namespace Infrastructure.InMemory;

public sealed class InMemoryPilotRepository : IPilotRepository
{
    private readonly Pilot[] _pilots =
    [
        new(Guid.NewGuid(), "Иван", "ivan", "1234"),
        new(Guid.NewGuid(), "Мария", "maria", "4321"),
        new(Guid.NewGuid(), "Борис", "boris", "5678"),
    ];

    public Pilot? FindByCredentials(string login, string password)
    {
        return _pilots.FirstOrDefault(pilot => pilot.Login == login && pilot.Password == password);
    }
}
