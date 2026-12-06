using Itmo.ObjectOrientedProgramming.Lab4.Models.Ships;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.FleetCommunication;

public interface IFleetMediator
{
    ShipInOperation? SelectTarget(IReadOnlyList<ShipInOperation> candidates);

    void Notify(FleetMessage message);
}
