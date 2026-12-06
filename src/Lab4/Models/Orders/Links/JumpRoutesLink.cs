using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Pilots;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Points;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Links;

internal sealed class JumpRoutesLink : IOrderLink
{
    private readonly IReadOnlyList<Pilot> _participants;

    private readonly Point _destination;

    private readonly string? _routeOriginIfEmpty;

    public JumpRoutesLink(IReadOnlyList<Pilot> participants, Point destination, string? routeOriginIfEmpty = null)
    {
        ArgumentNullException.ThrowIfNull(participants);
        ArgumentNullException.ThrowIfNull(destination);

        _participants = participants;
        _destination = destination;
        _routeOriginIfEmpty = routeOriginIfEmpty;
    }

    public OrderResult Process(IOrder order, Polygon polygon, OrderNext next)
    {
        if (!polygon.HasJumpRoutes(_participants, _destination, _routeOriginIfEmpty))
        {
            return new OrderResult.Rejected("точка недостижима из текущей точки флота");
        }

        return next(order, polygon);
    }
}
