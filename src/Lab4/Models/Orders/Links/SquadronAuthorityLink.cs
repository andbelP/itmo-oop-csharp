using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Links;

internal sealed class SquadronAuthorityLink : IOrderLink
{
    private readonly string _squadronName;

    public SquadronAuthorityLink(string squadronName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(squadronName);

        _squadronName = squadronName;
    }

    public OrderResult Process(IOrder order, Polygon polygon, OrderNext next)
    {
        if (!polygon.IsCommander(order.Author)
            && polygon.FindSquadron(_squadronName)?.Leader?.Callsign != order.Author)
        {
            return new OrderResult.Rejected("лидер эскадрильи командует только своей эскадрильей");
        }

        return next(order, polygon);
    }
}
