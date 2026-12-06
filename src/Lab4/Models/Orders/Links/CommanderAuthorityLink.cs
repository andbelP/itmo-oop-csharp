using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Links;

internal sealed class CommanderAuthorityLink : IOrderLink
{
    private readonly string _reason;

    public CommanderAuthorityLink(string reason)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);

        _reason = reason;
    }

    public OrderResult Process(IOrder order, Polygon polygon, OrderNext next)
    {
        if (!polygon.IsCommander(order.Author))
        {
            return new OrderResult.Rejected(_reason);
        }

        return next(order, polygon);
    }
}
