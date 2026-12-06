using Itmo.ObjectOrientedProgramming.Lab4.Models.Ships;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Strategies;

public sealed class HighestPriceFirstStrategy : ITargetSelectionStrategy
{
    public ShipInOperation? SelectTarget(IReadOnlyList<ShipInOperation> candidates)
        => candidates.OrderByDescending(candidate => ((VictimShip)candidate.Ship).Price).FirstOrDefault();
}
