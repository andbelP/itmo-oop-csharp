using Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Ships;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Links;

internal sealed class DisruptionEquipmentLink : IOrderLink
{
    private readonly string _executor;

    public DisruptionEquipmentLink(string executor)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(executor);

        _executor = executor;
    }

    public OrderResult Process(IOrder order, Polygon polygon, OrderNext next)
    {
        if (polygon.FindPilotShip(_executor)?.Ship is not PirateShip pirateShip || !pirateShip.CanDisruptEngines)
        {
            return new OrderResult.Rejected("исполнитель не оснащён модуляторами глушения");
        }

        return next(order, polygon);
    }
}
