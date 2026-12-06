using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Pilots;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Points;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Links;

internal sealed class FleetJumpFinalLink : IFinalOrderLink
{
    private readonly IReadOnlyList<Pilot> _participants;

    private readonly IReadOnlyList<Pilot> _skipped;

    private readonly Point _destination;

    public FleetJumpFinalLink(IReadOnlyList<Pilot> participants, IReadOnlyList<Pilot> skipped, Point destination)
    {
        ArgumentNullException.ThrowIfNull(participants);
        ArgumentNullException.ThrowIfNull(skipped);
        ArgumentNullException.ThrowIfNull(destination);

        _participants = participants;
        _skipped = skipped;
        _destination = destination;
    }

    public OrderResult Process(IOrder order, Polygon polygon)
    {
        foreach (Pilot pilot in _skipped)
        {
            polygon.Publish(new TickEvent.JumpSkipped(polygon.CurrentTick, pilot.Callsign));
        }

        polygon.StartGroupJump(_participants, _destination);
        polygon.Publish(new TickEvent.JumpOrderAccepted(polygon.CurrentTick, order.Author, _destination));
        return new OrderResult.Accepted(_skipped.Select(pilot => pilot.Callsign));
    }
}
