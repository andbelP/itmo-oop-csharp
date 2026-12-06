using Itmo.ObjectOrientedProgramming.Lab4.Models.Points;
using Itmo.ObjectOrientedProgramming.Lab4.Models.Ships.States;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Ships;

internal sealed class ShipCore
{
    public ShipCore(Ship ship, Point location, IShipState state, int? remainingHealth = null, Point? escapePoint = null)
    {
        Ship = ship;
        Location = location;
        State = state;
        RemainingHealth = remainingHealth;
        EscapePoint = escapePoint;
    }

    public Ship Ship { get; }

    public Point? EscapePoint { get; }

    public Point? Location { get; private set; }

    public ShipJump? Jump { get; private set; }

    public int? RemainingHealth { get; private set; }

    public int EarliestAccelerationTick { get; private set; } = 1;

    public IShipState? State { get; private set; }

    public Snapshot CreateSnapshot() => new(Location, Jump, RemainingHealth, EarliestAccelerationTick, State);

    public void RestoreSnapshot(Snapshot snapshot)
    {
        Location = snapshot.Location;
        Jump = snapshot.Jump;
        RemainingHealth = snapshot.RemainingHealth;
        EarliestAccelerationTick = snapshot.EarliestAccelerationTick;
        State = snapshot.State;
    }

    public void UpdateState(IShipState state) => State = state;

    public void PrepareJump(Point destination, int distance, int tick)
    {
        int departureTick = EscapePoint is null ? tick : tick + 1;
        int flightTicks = ((distance - 1) / Ship.Speed) + 1;
        Jump = new ShipJump(destination, departureTick, departureTick + flightTicks);
    }

    public void ClearJump() => Jump = null;

    public void LeavePosition() => Location = null;

    public void ArriveAt(Point destination)
    {
        Location = destination;
        ClearJump();
    }

    public void LeavePolygon()
    {
        ClearJump();
        LeavePosition();
        State = null;
    }

    public void DelayAcceleration(int tick) => EarliestAccelerationTick = tick + 1;

    public bool TryApplyDamage(int damage, IShipState stateOnDestruction)
    {
        int? health = RemainingHealth;
        if (health is null)
        {
            return false;
        }

        int remainingHealth = Math.Max(0, health.Value - damage);
        RemainingHealth = remainingHealth;

        if (remainingHealth == 0)
        {
            ClearJump();
            LeavePosition();
            UpdateState(stateOnDestruction);
        }

        return true;
    }

    internal sealed record Snapshot(
        Point? Location,
        ShipJump? Jump,
        int? RemainingHealth,
        int EarliestAccelerationTick,
        IShipState? State);
}
