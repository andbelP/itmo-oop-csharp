using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Ships;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Victims.Behaviors;

public interface IVictimBehavior
{
    void React(Polygon polygon, ShipInOperation victim);
}
