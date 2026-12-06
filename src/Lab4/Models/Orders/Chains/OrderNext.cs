using Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Orders.Chains;

internal delegate OrderResult OrderNext(IOrder order, Polygon polygon);
