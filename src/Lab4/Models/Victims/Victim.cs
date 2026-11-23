using Itmo.ObjectOrientedProgramming.Lab4.Models.Ships;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Victims;

public sealed record Victim
{
    public string Name { get; }

    public VictimShip Ship { get; }

    public Victim(string name, VictimShip ship)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(ship);

        Name = name;
        Ship = ship;
    }
}
