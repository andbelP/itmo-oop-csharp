using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Links;

internal sealed class ExecutorOnPositionLink : IOrderLink
{
    private readonly string _executor;

    public ExecutorOnPositionLink(string executor)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(executor);

        _executor = executor;
    }

    public OrderResult Process(IOrder order, Polygon polygon, OrderNext next)
    {
        if (polygon.FindPilotShip(_executor)?.IsOnPosition != true)
        {
            return new OrderResult.Rejected("исполнитель не на позиции");
        }

        return next(order, polygon);
    }
}
