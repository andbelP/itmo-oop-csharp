using Itmo.ObjectOrientedProgramming.Lab4.Models.Fleets;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Pilots;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Squadrons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.FleetVisitors;

public sealed class ShipCountVisitor : IFleetVisitor
{
    private readonly Dictionary<string, int> _counts = new(StringComparer.Ordinal);

    public IReadOnlyList<ShipCount> Counts => _counts
        .Select(count => new ShipCount(count.Key, count.Value))
        .ToList()
        .AsReadOnly();

    public void Visit(PirateFleet fleet)
    {
        ArgumentNullException.ThrowIfNull(fleet);

        foreach (Squadron squadron in fleet.Squadrons)
        {
            squadron.Accept(this);
        }
    }

    public void Visit(Squadron squadron)
    {
        ArgumentNullException.ThrowIfNull(squadron);

        foreach (Pilot pilot in squadron.Pilots)
        {
            pilot.Accept(this);
        }
    }

    public void Visit(Pilot pilot)
    {
        ArgumentNullException.ThrowIfNull(pilot);

        string shipClass = pilot.Ship.Name;
        _counts[shipClass] = _counts.GetValueOrDefault(shipClass) + 1;
    }
}
