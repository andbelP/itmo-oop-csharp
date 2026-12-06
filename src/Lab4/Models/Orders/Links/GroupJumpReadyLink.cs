using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Pilots;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Links;

internal sealed class GroupJumpReadyLink : IOrderLink
{
    private readonly IReadOnlyList<Pilot> _participants;

    public GroupJumpReadyLink(IReadOnlyList<Pilot> participants)
    {
        ArgumentNullException.ThrowIfNull(participants);

        _participants = participants;
    }

    public OrderResult Process(IOrder order, Polygon polygon, OrderNext next)
    {
        if (!polygon.CanStartGroupJump(_participants))
        {
            return new OrderResult.Rejected("корабль не готов к гиперпрыжку");
        }

        return next(order, polygon);
    }
}
