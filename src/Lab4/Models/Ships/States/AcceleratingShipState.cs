namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Ships.States;

internal sealed class AcceleratingShipState : IShipState
{
    public ShipStatus Status => ShipStatus.Accelerating;

    public bool BeginJump(ShipCore ship, int tick)
    {
        if (ship.Jump?.DepartureTick != tick)
        {
            return false;
        }

        ship.LeavePosition();
        ship.UpdateState(new InJumpShipState());
        return true;
    }

    public bool TryDisruptEngine(ShipCore ship)
    {
        ship.ClearJump();
        ship.UpdateState(new EngineDisruptedShipState());
        return true;
    }

    public bool TryTakeDamage(ShipCore ship, int damage)
        => ship.TryApplyDamage(damage, new DestroyedShipState());
}
