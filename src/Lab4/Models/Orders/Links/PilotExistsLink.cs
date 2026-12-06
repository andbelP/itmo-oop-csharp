using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Links;

internal sealed class PilotExistsLink : IOrderLink
{
    private readonly string _pilotCallsign;

    public PilotExistsLink(string pilotCallsign)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(pilotCallsign);

        _pilotCallsign = pilotCallsign;
    }

    public OrderResult Process(IOrder order, Polygon polygon, OrderNext next)
    {
        if (polygon.FindPilotShip(_pilotCallsign) is null)
        {
            return new OrderResult.Rejected("пилот не найден");
        }

        return next(order, polygon);
    }
}
