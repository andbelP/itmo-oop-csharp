using Itmo.ObjectOrientedProgramming.Lab4.Models.Ships;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Strategies;

public interface ITargetSelectionStrategy
{
    ShipInOperation? SelectTarget(IReadOnlyList<ShipInOperation> candidates);
}
