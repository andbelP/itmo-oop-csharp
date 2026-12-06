namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Ships.States;

internal sealed class EngineDisruptedShipState : IShipState
{
    public ShipStatus Status => ShipStatus.EngineDisrupted;

    public bool TryRestoreEngine(ShipCore ship, int tick)
    {
        ship.DelayAcceleration(tick);
        ship.UpdateState(new OnPositionShipState());
        return true;
    }

    public bool TryTakeDamage(ShipCore ship, int damage)
        => ship.TryApplyDamage(damage, new DestroyedShipState());
}
