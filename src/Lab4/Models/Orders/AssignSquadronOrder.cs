using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Links;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders;

public sealed record AssignSquadronOrder : IOrder
{
    public AssignSquadronOrder(string author, string pilotCallsign, string squadronName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(author);
        ArgumentException.ThrowIfNullOrWhiteSpace(pilotCallsign);
        ArgumentException.ThrowIfNullOrWhiteSpace(squadronName);

        Author = author;
        PilotCallsign = pilotCallsign;
        SquadronName = squadronName;
    }

    public string Author { get; }

    public string Name => "назначить пилоту эскадрилью";

    public bool RequiresSnapshot => false;

    public string PilotCallsign { get; }

    public string SquadronName { get; }

    public OrderResult Execute(Polygon polygon)
    {
        ArgumentNullException.ThrowIfNull(polygon);

        IOrderChain chain = new OrderChainBuilder()
            .Then(new KnownAuthorLink())
            .Then(new OperationActiveLink())
            .Then(new CommanderAuthorityLink("эскадрильи назначает только командир флота"))
            .Then(new PilotExistsLink(PilotCallsign))
            .Then(new SquadronExistsLink(SquadronName))
            .FinishWith(new AssignSquadronFinalLink(PilotCallsign, SquadronName));

        return chain.Process(this, polygon);
    }
}
