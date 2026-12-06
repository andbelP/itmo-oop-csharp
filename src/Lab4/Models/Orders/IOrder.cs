using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders;

public interface IOrder
{
    string Author { get; }

    string Name { get; }

    bool RequiresSnapshot => true;

    OrderResult Execute(Polygon polygon);
}
