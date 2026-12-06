using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Links;

internal sealed class VictimExistsLink : IOrderLink
{
    private readonly string _victimName;

    public VictimExistsLink(string victimName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(victimName);

        _victimName = victimName;
    }

    public OrderResult Process(IOrder order, Polygon polygon, OrderNext next)
    {
        if (polygon.FindVictimShip(_victimName) is null)
        {
            return new OrderResult.Rejected("цель не найдена");
        }

        return next(order, polygon);
    }
}
