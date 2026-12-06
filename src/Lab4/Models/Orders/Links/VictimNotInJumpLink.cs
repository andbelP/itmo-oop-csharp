using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Links;

internal sealed class VictimNotInJumpLink : IOrderLink
{
    private readonly string _victimName;

    public VictimNotInJumpLink(string victimName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(victimName);

        _victimName = victimName;
    }

    public OrderResult Process(IOrder order, Polygon polygon, OrderNext next)
    {
        if (polygon.FindVictimShip(_victimName)?.IsInJump == true)
        {
            return new OrderResult.Rejected("цель в гиперпрыжке");
        }

        return next(order, polygon);
    }
}
