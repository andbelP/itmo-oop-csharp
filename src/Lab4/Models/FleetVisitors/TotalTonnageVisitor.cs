using Itmo.ObjectOrientedProgramming.Lab4.Models.Fleets;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Pilots;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Squadrons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.FleetVisitors;

public sealed class TotalTonnageVisitor : IFleetVisitor
{
    public long TotalTonnage { get; private set; }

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

        TotalTonnage += pilot.Ship.Tonnage;
    }
}
