using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Chains;

internal sealed class OrderChain : IOrderChain
{
    private readonly OrderNext _first;

    public OrderChain(OrderNext first)
    {
        ArgumentNullException.ThrowIfNull(first);

        _first = first;
    }

    public OrderResult Process(IOrder order, Polygon polygon)
        => _first(order, polygon);
}
