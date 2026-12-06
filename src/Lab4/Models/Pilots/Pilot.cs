using Itmo.ObjectOrientedProgramming.Lab4.Models.FleetVisitors;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Ships;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Pilots;

public sealed record Pilot
{
    public string Callsign { get; }

    public PirateShip Ship { get; }

    public bool AcceptsFleetJump { get; }

    public Pilot(string callsign, PirateShip ship, bool acceptsFleetJump = true)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(callsign);
        ArgumentNullException.ThrowIfNull(ship);

        Callsign = callsign;
        Ship = ship;
        AcceptsFleetJump = acceptsFleetJump;
    }

    public void Accept(IFleetVisitor visitor)
    {
        ArgumentNullException.ThrowIfNull(visitor);

        visitor.Visit(this);
    }
}
