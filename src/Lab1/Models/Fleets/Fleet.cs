using Itmo.ObjectOrientedProgramming.Lab1.Models.Ships;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Strategy;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Fleets;

public record Fleet
{
    public IReadOnlyList<Ship> Ships { get; }

    public IHoldingStrategy HoldingStrategy { get; }

    public decimal FleetSpeed => Ships.Min(o => o.Speed);

    public decimal HourlyBookingCost => Ships.Sum(ship => ship.BookingCost);

    public Fleet(IReadOnlyCollection<Ship> ships, IHoldingStrategy holdingStrategy)
    {
        if (ships is null)
        {
            throw new ArgumentException("Ships in fleet can't be null", nameof(ships));
        }

        if (holdingStrategy is null)
        {
            throw new ArgumentException("Strategy in fleet can't be null", nameof(holdingStrategy));
        }

        if (ships.Count == 0)
        {
            throw new ArgumentException("Ships in fleet can't be empty", nameof(ships));
        }

        Ships = new List<Ship>(ships);
        HoldingStrategy = holdingStrategy;
    }
}