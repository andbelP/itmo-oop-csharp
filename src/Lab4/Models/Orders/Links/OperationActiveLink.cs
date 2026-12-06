using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Links;

internal sealed class OperationActiveLink : IOrderLink
{
    public OrderResult Process(IOrder order, Polygon polygon, OrderNext next)
    {
        if (polygon.IsComplete)
        {
            return new OrderResult.Rejected("операция завершена");
        }

        return next(order, polygon);
    }
}
