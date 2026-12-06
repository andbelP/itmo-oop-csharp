using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Links;

internal sealed class AssignSquadronLeaderFinalLink : IFinalOrderLink
{
    private readonly string _squadronName;

    private readonly string _pilotCallsign;

    public AssignSquadronLeaderFinalLink(string squadronName, string pilotCallsign)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(squadronName);
        ArgumentException.ThrowIfNullOrWhiteSpace(pilotCallsign);

        _squadronName = squadronName;
        _pilotCallsign = pilotCallsign;
    }

    public OrderResult Process(IOrder order, Polygon polygon)
    {
        return new OrderResult.Accepted(polygon.AssignSquadronLeader(_squadronName, _pilotCallsign));
    }
}
