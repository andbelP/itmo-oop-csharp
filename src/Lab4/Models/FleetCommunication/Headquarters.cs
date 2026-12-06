using Itmo.ObjectOrientedProgramming.Lab4.Models.Ships;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Strategies;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.FleetCommunication;

public sealed class Headquarters : IFleetMediator
{
    private readonly ITargetSelectionStrategy _strategy;
    private readonly IFleetMessageReceiver[] _mainTargetReceivers;
    private readonly IFleetMessageReceiver[] _interceptionReceivers;

    public Headquarters(
        ITargetSelectionStrategy strategy,
        IReadOnlyList<IFleetMessageReceiver> mainTargetReceivers,
        IReadOnlyList<IFleetMessageReceiver>? interceptionReceivers = null)
    {
        ArgumentNullException.ThrowIfNull(strategy);
        ArgumentNullException.ThrowIfNull(mainTargetReceivers);

        _strategy = strategy;
        _mainTargetReceivers = mainTargetReceivers.ToArray();
        _interceptionReceivers = interceptionReceivers?.ToArray() ?? [];
    }

    public ShipInOperation? SelectTarget(IReadOnlyList<ShipInOperation> candidates)
    {
        ShipInOperation? target = _strategy.SelectTarget(candidates);
        if (target is not null)
        {
            Notify(new FleetMessage.MainTargetAssigned(target.Name));
        }

        return target;
    }

    public void Notify(FleetMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);

        IFleetMessageReceiver[] receivers = message switch
        {
            FleetMessage.MainTargetAssigned => _mainTargetReceivers,
            FleetMessage.TargetCaught or FleetMessage.TargetLost => _interceptionReceivers,
            _ => [],
        };

        foreach (IFleetMessageReceiver receiver in receivers)
        {
            receiver.Receive(message);
        }
    }
}
