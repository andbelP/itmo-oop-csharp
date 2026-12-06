using Itmo.ObjectOrientedProgramming.Lab4.Models.Fleets;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Pilots;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Squadrons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.FleetVisitors;

public interface IFleetVisitor
{
    void Visit(PirateFleet fleet);

    void Visit(Squadron squadron);

    void Visit(Pilot pilot);
}
