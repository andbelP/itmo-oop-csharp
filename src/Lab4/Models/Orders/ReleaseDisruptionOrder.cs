using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Links;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders;

public sealed record ReleaseDisruptionOrder : IOrder
{
    public ReleaseDisruptionOrder(string author, string executor)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(author);
        ArgumentException.ThrowIfNullOrWhiteSpace(executor);

        Author = author;
        Executor = executor;
    }

    public string Author { get; }

    public string Name => "снять глушение";

    public string Executor { get; }

    public OrderResult Execute(Polygon polygon)
    {
        ArgumentNullException.ThrowIfNull(polygon);

        IOrderChain chain = new OrderChainBuilder()
            .Then(new KnownAuthorLink())
            .Then(new OperationActiveLink())
            .Then(new CommanderOrLeaderLink("глушение приказывают командир флота или лидер эскадрильи"))
            .Then(new ExecutorExistsLink(Executor))
            .Then(new ExecutorAuthorityLink(Executor))
            .Then(new ActiveDisruptionLink(Executor))
            .FinishWith(new ReleaseDisruptionFinalLink(Executor));

        return chain.Process(this, polygon);
    }
}
