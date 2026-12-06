using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Links;

internal sealed class ReleaseDisruptionFinalLink : IFinalOrderLink
{
    private readonly string _executor;

    public ReleaseDisruptionFinalLink(string executor)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(executor);

        _executor = executor;
    }

    public OrderResult Process(IOrder order, Polygon polygon)
    {
        polygon.ReleaseDisruption(_executor);
        return new OrderResult.Accepted();
    }
}
