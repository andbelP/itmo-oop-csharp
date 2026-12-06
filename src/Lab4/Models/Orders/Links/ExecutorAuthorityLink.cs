using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Links;

internal sealed class ExecutorAuthorityLink : IOrderLink
{
    private readonly string _executor;

    public ExecutorAuthorityLink(string executor)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(executor);

        _executor = executor;
    }

    public OrderResult Process(IOrder order, Polygon polygon, OrderNext next)
    {
        if (!polygon.IsCommander(order.Author)
            && polygon.FindPilotSquadron(_executor)?.Leader?.Callsign != order.Author)
        {
            return new OrderResult.Rejected("лидер эскадрильи командует только своей эскадрильей");
        }

        return next(order, polygon);
    }
}
