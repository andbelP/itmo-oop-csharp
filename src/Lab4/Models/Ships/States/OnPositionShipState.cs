using Itmo.ObjectOrientedProgramming.Lab4.Models.Points;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Ships.States;

internal sealed class OnPositionShipState : IShipState
{
    public ShipStatus Status => ShipStatus.OnPosition;

    public bool IsOnPosition => true;

    public bool CanStartJump(ShipCore ship, int tick) => tick >= ship.EarliestAccelerationTick;

    public bool TryStartJump(ShipCore ship, Point destination, int distance, int tick)
    {
        if (!CanStartJump(ship, tick))
        {
            return false;
        }

        ship.PrepareJump(destination, distance, tick);
        ship.UpdateState(new AcceleratingShipState());
        return true;
    }

    public bool TryDisruptEngine(ShipCore ship)
    {
        ship.UpdateState(new EngineDisruptedShipState());
        return true;
    }

    public bool TryTakeDamage(ShipCore ship, int damage)
        => ship.TryApplyDamage(damage, new DestroyedShipState());
}
