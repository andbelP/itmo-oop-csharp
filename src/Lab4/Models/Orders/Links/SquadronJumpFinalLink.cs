using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Pilots;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Points;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Links;

internal sealed class SquadronJumpFinalLink : IFinalOrderLink
{
    private readonly IReadOnlyList<Pilot> _participants;

    private readonly string _squadronName;

    private readonly Point _destination;

    public SquadronJumpFinalLink(IReadOnlyList<Pilot> participants, string squadronName, Point destination)
    {
        ArgumentNullException.ThrowIfNull(participants);
        ArgumentException.ThrowIfNullOrWhiteSpace(squadronName);
        ArgumentNullException.ThrowIfNull(destination);

        _participants = participants;
        _squadronName = squadronName;
        _destination = destination;
    }

    public OrderResult Process(IOrder order, Polygon polygon)
    {
        polygon.StartGroupJump(_participants, _destination);
        polygon.Publish(new TickEvent.JumpOrderAccepted(polygon.CurrentTick, order.Author, _destination, _squadronName));
        return new OrderResult.Accepted();
    }
}
