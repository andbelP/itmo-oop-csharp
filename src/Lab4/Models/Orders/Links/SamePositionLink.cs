using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Links;

internal sealed class SamePositionLink : IOrderLink
{
    private readonly string _executor;

    private readonly string _victimName;

    public SamePositionLink(string executor, string victimName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(executor);
        ArgumentException.ThrowIfNullOrWhiteSpace(victimName);

        _executor = executor;
        _victimName = victimName;
    }

    public OrderResult Process(IOrder order, Polygon polygon, OrderNext next)
    {
        if (polygon.FindPilotShip(_executor)?.Location != polygon.FindVictimShip(_victimName)?.Location)
        {
            return new OrderResult.Rejected("цель на другой позиции");
        }

        return next(order, polygon);
    }
}
