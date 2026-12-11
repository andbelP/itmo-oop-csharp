using Core.Domain;

namespace Core.Repositories;

public interface IPilotRepository
{
    Pilot? FindByCredentials(string login, string password);
}
