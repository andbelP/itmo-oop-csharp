using Core.Domain;

namespace Core.Session;

public sealed class CurrentPilotManager
{
    public Pilot? Pilot { get; set; }
}
