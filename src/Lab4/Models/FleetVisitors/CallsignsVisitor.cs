using Itmo.ObjectOrientedProgramming.Lab4.Models.Fleets;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Pilots;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Squadrons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.FleetVisitors;

public sealed class CallsignsVisitor : IFleetVisitor
{
    private readonly List<string> _callsigns = [];

    public IReadOnlyList<string> Callsigns => _callsigns.ToList().AsReadOnly();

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

        _callsigns.Add(pilot.Callsign);
    }
}
