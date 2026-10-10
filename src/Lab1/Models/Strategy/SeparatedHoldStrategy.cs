using Itmo.ObjectOrientedProgramming.Lab1.Models.States;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Strategy;

public class SeparatedHoldStrategy : IHoldingStrategy
{
    public bool PlaceOreToShip(decimal volume, int shipIndex, IReadOnlyList<ShipState> shipStates)
    {
        ShipState currentShip = shipStates[shipIndex];
        if (currentShip.FreeSpace < volume)
        {
            return false;
        }

        currentShip.AddOre(volume);
        return true;
    }
}