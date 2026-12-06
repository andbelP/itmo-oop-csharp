using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Chains;

internal interface IFinalOrderLink
{
    OrderResult Process(IOrder order, Polygon polygon);
}
