using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Links;

internal sealed class VictimInOperationLink : IOrderLink
{
    private readonly string _victimName;

    public VictimInOperationLink(string victimName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(victimName);

        _victimName = victimName;
    }

    public OrderResult Process(IOrder order, Polygon polygon, OrderNext next)
    {
        if (polygon.FindVictimShip(_victimName)?.IsInOperation != true)
        {
            return new OrderResult.Rejected("цель уничтожена или покинула полигон");
        }

        return next(order, polygon);
    }
}
