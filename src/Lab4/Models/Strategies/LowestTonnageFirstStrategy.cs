using Itmo.ObjectOrientedProgramming.Lab4.Models.Ships;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Strategies;

public sealed class LowestTonnageFirstStrategy : ITargetSelectionStrategy
{
    public ShipInOperation? SelectTarget(IReadOnlyList<ShipInOperation> candidates)
        => candidates.OrderBy(candidate => candidate.Ship.Tonnage).FirstOrDefault();
}
