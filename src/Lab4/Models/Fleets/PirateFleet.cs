using Itmo.ObjectOrientedProgramming.Lab4.Models.FleetVisitors;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Pilots;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Squadrons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Fleets;

public sealed record PirateFleet
{
    public IReadOnlyList<Squadron> Squadrons { get; }

    public Pilot Commander { get; }

    public PirateFleet(IReadOnlyList<Squadron> squadrons, Pilot commander)
    {
        ArgumentNullException.ThrowIfNull(squadrons);
        ArgumentNullException.ThrowIfNull(commander);

        var squadronList = squadrons.ToList();
        if (squadronList.Count == 0)
        {
            throw new ArgumentException("Fleet cannot be empty.", nameof(squadrons));
        }

        if (squadronList.Any(squadron => squadron is null))
        {
            throw new ArgumentException("Fleet cannot contain a null squadron.", nameof(squadrons));
        }

        if (squadronList.Select(squadron => squadron.Name).Distinct(StringComparer.Ordinal).Count() != squadronList.Count)
        {
            throw new ArgumentException("Squadron names must be unique within a fleet.", nameof(squadrons));
        }

        var pilots = squadronList.SelectMany(squadron => squadron.Pilots).ToList();
        if (pilots.Select(pilot => pilot.Callsign).Distinct(StringComparer.Ordinal).Count() != pilots.Count)
        {
            throw new ArgumentException("Pilot callsigns must be unique within a fleet.", nameof(squadrons));
        }

        if (!pilots.Contains(commander))
        {
            throw new ArgumentException("Commander must belong to the fleet.", nameof(commander));
        }

        Squadrons = squadronList.AsReadOnly();
        Commander = commander;
    }

    public void Accept(IFleetVisitor visitor)
    {
        ArgumentNullException.ThrowIfNull(visitor);

        visitor.Visit(this);
    }
}
