using Itmo.ObjectOrientedProgramming.Lab1.Models.States;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Strategy;

public class SharedHoldStrategy : IHoldingStrategy
{
    public bool PlaceOreToShip(decimal volume, int shipIndex, IReadOnlyList<ShipState> shipStates)
    {
        decimal totalFreeSpace = shipStates.Sum(p => p.FreeSpace);
        if (totalFreeSpace < volume)
        {
            return false;
        }

        decimal remaining = volume;
        ShipState currentShip = shipStates[shipIndex];
        decimal toCurrent = Math.Min(remaining, currentShip.FreeSpace);
        if (toCurrent > 0)
        {
            currentShip.AddOre(toCurrent);
            remaining -= toCurrent;
        }

        for (int i = 0; i < shipStates.Count && remaining > 0; i++)
        {
            if (i == shipIndex)
            {
                continue;
            }

            ShipState ship = shipStates[i];
            decimal toAdd = Math.Min(remaining, ship.FreeSpace);
            if (toAdd > 0)
            {
                ship.AddOre(toAdd);
                remaining -= toAdd;
            }
        }

        return true;
    }
}