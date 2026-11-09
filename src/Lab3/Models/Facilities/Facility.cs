using Lab3.Models.Activities;
using Lab3.Models.Facilities.FacilityTypes;

namespace Lab3.Models.Facilities;

public sealed class Facility
{
    public Facility(string name, FacilityType type, int solarSystemId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(type);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(solarSystemId);

        Name = name;
        Type = type;
        SolarSystemId = solarSystemId;
    }

    public string Name { get; }

    public FacilityType Type { get; }

    public int SolarSystemId { get; }

    public FacilityBonuses? FindBonuses(ActivityKind activityKind)
    {
        return Type.FindBonuses(activityKind);
    }
}