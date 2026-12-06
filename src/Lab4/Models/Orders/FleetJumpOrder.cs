using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Links;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Pilots;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Points;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders;

public sealed record FleetJumpOrder : IOrder
{
    public FleetJumpOrder(string author, Point destination)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(author);
        ArgumentNullException.ThrowIfNull(destination);

        Author = author;
        Destination = destination;
    }

    public string Author { get; }

    public string Name => "гиперпрыжок";

    public Point Destination { get; }

    public OrderResult Execute(Polygon polygon)
    {
        ArgumentNullException.ThrowIfNull(polygon);

        Pilot[] pilots = polygon.Pirates.Squadrons.SelectMany(squadron => squadron.Pilots).ToArray();
        Pilot[] participants = pilots.Where(pilot => pilot.AcceptsFleetJump).ToArray();
        Pilot[] skipped = pilots.Where(pilot => !pilot.AcceptsFleetJump).ToArray();

        IOrderChain chain = new OrderChainBuilder()
            .Then(new KnownAuthorLink())
            .Then(new OperationActiveLink())
            .Then(new CommanderAuthorityLink("флотовый гиперпрыжок приказывает только командир флота"))
            .Then(new GroupJumpReadyLink(participants))
            .Then(new JumpRoutesLink(participants, Destination, polygon.Pirates.Commander.Callsign))
            .FinishWith(new FleetJumpFinalLink(participants, skipped, Destination));

        return chain.Process(this, polygon);
    }
}
