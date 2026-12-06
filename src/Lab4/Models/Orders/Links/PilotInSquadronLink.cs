using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Links;

internal sealed class PilotInSquadronLink : IOrderLink
{
    private readonly string _pilotCallsign;

    private readonly string _squadronName;

    public PilotInSquadronLink(string pilotCallsign, string squadronName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(pilotCallsign);
        ArgumentException.ThrowIfNullOrWhiteSpace(squadronName);

        _pilotCallsign = pilotCallsign;
        _squadronName = squadronName;
    }

    public OrderResult Process(IOrder order, Polygon polygon, OrderNext next)
    {
        if (polygon.FindPilotSquadron(_pilotCallsign)?.Name != _squadronName)
        {
            return new OrderResult.Rejected("пилот не состоит в этой эскадрилье");
        }

        return next(order, polygon);
    }
}
