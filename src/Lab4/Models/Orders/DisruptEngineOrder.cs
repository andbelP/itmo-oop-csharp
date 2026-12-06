using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Links;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders;

public sealed record DisruptEngineOrder : IOrder
{
    public DisruptEngineOrder(string author, string executor, string victimName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(author);
        ArgumentException.ThrowIfNullOrWhiteSpace(executor);
        ArgumentException.ThrowIfNullOrWhiteSpace(victimName);

        Author = author;
        Executor = executor;
        VictimName = victimName;
    }

    public string Author { get; }

    public string Name => "глушение двигателя";

    public string Executor { get; }

    public string VictimName { get; }

    public OrderResult Execute(Polygon polygon)
    {
        ArgumentNullException.ThrowIfNull(polygon);

        IOrderChain chain = new OrderChainBuilder()
            .Then(new KnownAuthorLink())
            .Then(new OperationActiveLink())
            .Then(new CommanderOrLeaderLink("глушение приказывают командир флота или лидер эскадрильи"))
            .Then(new ExecutorExistsLink(Executor))
            .Then(new ExecutorAuthorityLink(Executor))
            .Then(new DisruptionEquipmentLink(Executor))
            .Then(new ExecutorOnPositionLink(Executor))
            .Then(new VictimExistsLink(VictimName))
            .Then(new VictimInOperationLink(VictimName))
            .Then(new VictimNotInJumpLink(VictimName))
            .Then(new VictimNotHeldByAnotherLink(Executor, VictimName))
            .Then(new SamePositionLink(Executor, VictimName))
            .FinishWith(new DisruptEngineFinalLink(Executor, VictimName));

        return chain.Process(this, polygon);
    }
}
