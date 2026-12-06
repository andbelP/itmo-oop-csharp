using Itmo.ObjectOrientedProgramming.Lab4.Models.Points;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Ships;

internal sealed record ShipJump(Point Destination, int DepartureTick, int ArrivalTick);
