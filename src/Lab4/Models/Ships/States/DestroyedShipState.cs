namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Ships.States;

internal sealed class DestroyedShipState : IShipState
{
    public ShipStatus Status => ShipStatus.Destroyed;

    public bool IsInOperation => false;
}
