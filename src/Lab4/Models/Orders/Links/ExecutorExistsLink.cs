using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Links;

internal sealed class ExecutorExistsLink : IOrderLink
{
    private readonly string _executor;

    public ExecutorExistsLink(string executor)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(executor);

        _executor = executor;
    }

    public OrderResult Process(IOrder order, Polygon polygon, OrderNext next)
    {
        if (polygon.FindPilotShip(_executor) is null)
        {
            return new OrderResult.Rejected("исполнитель не найден");
        }

        return next(order, polygon);
    }
}
