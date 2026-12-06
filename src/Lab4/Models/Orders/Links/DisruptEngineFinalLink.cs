using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Links;

internal sealed class DisruptEngineFinalLink : IFinalOrderLink
{
    private readonly string _executor;

    private readonly string _victimName;

    public DisruptEngineFinalLink(string executor, string victimName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(executor);
        ArgumentException.ThrowIfNullOrWhiteSpace(victimName);

        _executor = executor;
        _victimName = victimName;
    }

    public OrderResult Process(IOrder order, Polygon polygon)
    {
        return polygon.TryDisruptEngine(_executor, _victimName)
            ? new OrderResult.Accepted()
            : new OrderResult.Rejected("двигатель цели уже заглушен");
    }
}
