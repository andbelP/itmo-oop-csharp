using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Links;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders;

public sealed record AssignSquadronLeaderOrder : IOrder
{
    public AssignSquadronLeaderOrder(string author, string squadronName, string pilotCallsign)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(author);
        ArgumentException.ThrowIfNullOrWhiteSpace(squadronName);
        ArgumentException.ThrowIfNullOrWhiteSpace(pilotCallsign);

        Author = author;
        SquadronName = squadronName;
        PilotCallsign = pilotCallsign;
    }

    public string Author { get; }

    public string Name => "назначить лидера эскадрильи";

    public bool RequiresSnapshot => false;

    public string SquadronName { get; }

    public string PilotCallsign { get; }

    public OrderResult Execute(Polygon polygon)
    {
        ArgumentNullException.ThrowIfNull(polygon);

        IOrderChain chain = new OrderChainBuilder()
            .Then(new KnownAuthorLink())
            .Then(new OperationActiveLink())
            .Then(new CommanderAuthorityLink("лидера назначает только командир флота"))
            .Then(new PilotExistsLink(PilotCallsign))
            .Then(new SquadronExistsLink(SquadronName))
            .Then(new PilotInSquadronLink(PilotCallsign, SquadronName))
            .FinishWith(new AssignSquadronLeaderFinalLink(SquadronName, PilotCallsign));

        return chain.Process(this, polygon);
    }
}
