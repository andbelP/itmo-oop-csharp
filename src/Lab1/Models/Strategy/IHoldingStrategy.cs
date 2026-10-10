using Itmo.ObjectOrientedProgramming.Lab1.Models.States;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Strategy;

public interface IHoldingStrategy
{
    bool PlaceOreToShip(decimal volume, int shipIndex, IReadOnlyList<ShipState> shipStates);
}