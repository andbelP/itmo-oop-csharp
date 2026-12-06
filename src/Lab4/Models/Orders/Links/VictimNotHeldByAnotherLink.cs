using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Links;

internal sealed class VictimNotHeldByAnotherLink : IOrderLink
{
    private readonly string _executor;

    private readonly string _victimName;

    public VictimNotHeldByAnotherLink(string executor, string victimName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(executor);
        ArgumentException.ThrowIfNullOrWhiteSpace(victimName);

        _executor = executor;
        _victimName = victimName;
    }

    public OrderResult Process(IOrder order, Polygon polygon, OrderNext next)
    {
        string? owner = polygon.FindDisruptor(_victimName);
        if (owner is not null && owner != _executor)
        {
            return new OrderResult.Rejected("цель уже заглушена другим перехватчиком");
        }

        return next(order, polygon);
    }
}
