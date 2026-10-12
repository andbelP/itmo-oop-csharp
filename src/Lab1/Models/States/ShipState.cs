using Itmo.ObjectOrientedProgramming.Lab1.Models.Ships;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.States;

public class ShipState
{
    public Ship Ship { get; init; }

    public decimal Capacity => Ship.HoldVolume;

    public decimal OccupiedSpace { get; private set; }

    public decimal FreeSpace => Capacity - OccupiedSpace;

    public ShipState(Ship ship)
    {
        Ship = ship;
    }

    public void AddOre(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount to add must be positive.");
        }

        if (amount > FreeSpace)
        {
            throw new InvalidOperationException("Cannot add ore exceeding free space.");
        }

        OccupiedSpace += amount;
    }

    public void ClearHold()
    {
        OccupiedSpace = 0;
    }
}