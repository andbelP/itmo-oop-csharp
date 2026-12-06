using Itmo.ObjectOrientedProgramming.Lab4.Models.FleetVisitors;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Pilots;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Squadrons;

public sealed record Squadron
{
    public string Name { get; }

    public IReadOnlyList<Pilot> Pilots { get; }

    public Pilot? Leader { get; }

    public Squadron(string name, IReadOnlyList<Pilot> pilots, Pilot? leader)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(pilots);

        var pilotList = pilots.ToList();
        if (pilotList.Any(pilot => pilot is null))
        {
            throw new ArgumentException("Squadron cannot contain a null pilot.", nameof(pilots));
        }

        if (pilotList.Select(pilot => pilot.Callsign).Distinct(StringComparer.Ordinal).Count() != pilotList.Count)
        {
            throw new ArgumentException("Pilot callsigns must be unique within a squadron.", nameof(pilots));
        }

        if (leader is not null && !pilotList.Contains(leader))
        {
            throw new ArgumentException("Leader must belong to the squadron.", nameof(leader));
        }

        Name = name;
        Pilots = pilotList.AsReadOnly();
        Leader = leader;
    }

    public void Accept(IFleetVisitor visitor)
    {
        ArgumentNullException.ThrowIfNull(visitor);

        visitor.Visit(this);
    }
}
