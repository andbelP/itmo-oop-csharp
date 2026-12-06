using Itmo.ObjectOrientedProgramming.Lab4.Models.Points;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Ships.States;

internal interface IShipState
{
    ShipStatus Status { get; }

    bool IsInOperation => true;

    bool IsOnPosition => false;

    bool IsInJump => false;

    bool CanStartJump(ShipCore ship, int tick) => false;

    bool TryStartJump(ShipCore ship, Point destination, int distance, int tick) => false;

    bool BeginJump(ShipCore ship, int tick) => false;

    bool CompleteJump(ShipCore ship, int tick) => false;

    bool TryDisruptEngine(ShipCore ship) => false;

    bool TryRestoreEngine(ShipCore ship, int tick) => false;

    bool TryTakeDamage(ShipCore ship, int damage) => false;
}
