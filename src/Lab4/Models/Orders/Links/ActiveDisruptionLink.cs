using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Links;

internal sealed class ActiveDisruptionLink : IOrderLink
{
    private readonly string _executor;

    public ActiveDisruptionLink(string executor)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(executor);

        _executor = executor;
    }

    public OrderResult Process(IOrder order, Polygon polygon, OrderNext next)
    {
        if (polygon.FindDisruptedVictim(_executor) is null)
        {
            return new OrderResult.Rejected("исполнитель никого не глушит");
        }

        return next(order, polygon);
    }
}
