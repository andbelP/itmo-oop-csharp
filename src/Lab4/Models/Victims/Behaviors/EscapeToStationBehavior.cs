using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Ships;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Victims.Behaviors;

public sealed record EscapeToStationBehavior : IVictimBehavior
{
    public void React(Polygon polygon, ShipInOperation victim)
    {
        ArgumentNullException.ThrowIfNull(polygon);
        ArgumentNullException.ThrowIfNull(victim);

        polygon.TryStartVictimJump(victim.Name);
    }
}
