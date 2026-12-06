using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Links;

internal sealed class AssignSquadronFinalLink : IFinalOrderLink
{
    private readonly string _pilotCallsign;

    private readonly string _squadronName;

    public AssignSquadronFinalLink(string pilotCallsign, string squadronName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(pilotCallsign);
        ArgumentException.ThrowIfNullOrWhiteSpace(squadronName);

        _pilotCallsign = pilotCallsign;
        _squadronName = squadronName;
    }

    public OrderResult Process(IOrder order, Polygon polygon)
    {
        return new OrderResult.Accepted(polygon.AssignSquadron(_pilotCallsign, _squadronName));
    }
}
