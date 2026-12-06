namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Ships.States;

internal sealed class InJumpShipState : IShipState
{
    public ShipStatus Status => ShipStatus.InJump;

    public bool IsInJump => true;

    public bool CompleteJump(ShipCore ship, int tick)
    {
        ShipJump? jump = ship.Jump;
        if (jump is null || jump.ArrivalTick != tick)
        {
            return false;
        }

        if (jump.Destination == ship.EscapePoint)
        {
            ship.LeavePolygon();
            return true;
        }

        ship.ArriveAt(jump.Destination);
        ship.UpdateState(new OnPositionShipState());
        return true;
    }
}
