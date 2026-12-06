using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Links;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Pilots;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Points;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Ships;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders;

public sealed record SquadronJumpOrder : IOrder
{
    public SquadronJumpOrder(string author, string squadronName, Point destination)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(author);
        ArgumentException.ThrowIfNullOrWhiteSpace(squadronName);
        ArgumentNullException.ThrowIfNull(destination);

        Author = author;
        SquadronName = squadronName;
        Destination = destination;
    }

    public string Author { get; }

    public string Name => "гиперпрыжок";

    public string SquadronName { get; }

    public Point Destination { get; }

    public OrderResult Execute(Polygon polygon)
    {
        ArgumentNullException.ThrowIfNull(polygon);

        IReadOnlyList<Pilot> pilots = polygon.FindSquadron(SquadronName)?.Pilots ?? [];
        var participants = new List<Pilot>();
        foreach (Pilot pilot in pilots)
        {
            ShipInOperation? ship = polygon.FindPilotShip(pilot.Callsign);
            if (ship != null && ship.IsInJump && ship.Destination == Destination)
            {
                continue;
            }

            participants.Add(pilot);
        }

        IOrderChain chain = new OrderChainBuilder()
            .Then(new KnownAuthorLink())
            .Then(new OperationActiveLink())
            .Then(new CommanderOrLeaderLink("гиперпрыжок эскадрильи приказывают командир флота или лидер эскадрильи"))
            .Then(new SquadronExistsLink(SquadronName))
            .Then(new SquadronAuthorityLink(SquadronName))
            .Then(new GroupJumpReadyLink(participants))
            .Then(new JumpRoutesLink(participants, Destination))
            .FinishWith(new SquadronJumpFinalLink(participants, SquadronName, Destination));

        return chain.Process(this, polygon);
    }
}
