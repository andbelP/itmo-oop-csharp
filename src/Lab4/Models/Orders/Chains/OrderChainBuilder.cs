namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Chains;

internal sealed class OrderChainBuilder
{
    private readonly List<IOrderLink> _links = [];

    public OrderChainBuilder Then(IOrderLink link)
    {
        ArgumentNullException.ThrowIfNull(link);

        _links.Add(link);
        return this;
    }

    public IOrderChain FinishWith(IFinalOrderLink final)
    {
        ArgumentNullException.ThrowIfNull(final);

        OrderNext continuation = final.Process;

        for (int i = _links.Count - 1; i >= 0; i--)
        {
            IOrderLink link = _links[i];
            OrderNext tail = continuation;
            continuation = (order, polygon) => link.Process(order, polygon, tail);
        }

        return new OrderChain(continuation);
    }
}
