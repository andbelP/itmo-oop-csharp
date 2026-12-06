using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Links;

internal sealed class KnownAuthorLink : IOrderLink
{
    public OrderResult Process(IOrder order, Polygon polygon, OrderNext next)
    {
        if (polygon.FindPilotShip(order.Author) is null)
        {
            return new OrderResult.Rejected("неизвестный автор приказа");
        }

        return next(order, polygon);
    }
}
