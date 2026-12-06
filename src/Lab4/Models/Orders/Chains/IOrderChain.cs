using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Chains;

internal interface IOrderChain
{
    OrderResult Process(IOrder order, Polygon polygon);
}
