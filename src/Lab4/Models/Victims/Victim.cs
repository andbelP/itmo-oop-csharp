using Itmo.ObjectOrientedProgramming.Lab4.Models.Ships;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Victims.Behaviors;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Victims;

public sealed record Victim
{
    public string Name { get; }

    public VictimShip Ship { get; }

    public IVictimBehavior Behavior { get; }

    public Victim(string name, VictimShip ship)
        : this(name, ship, new EscapeToStationBehavior())
    {
    }

    public Victim(string name, VictimShip ship, IVictimBehavior behavior)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(ship);
        ArgumentNullException.ThrowIfNull(behavior);

        Name = name;
        Ship = ship;
        Behavior = behavior;
    }
}
