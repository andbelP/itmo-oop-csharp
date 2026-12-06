using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Links;

internal sealed class SquadronExistsLink : IOrderLink
{
    private readonly string _squadronName;

    public SquadronExistsLink(string squadronName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(squadronName);

        _squadronName = squadronName;
    }

    public OrderResult Process(IOrder order, Polygon polygon, OrderNext next)
    {
        if (polygon.FindSquadron(_squadronName) is null)
        {
            return new OrderResult.Rejected("эскадрилья не найдена");
        }

        return next(order, polygon);
    }
}
