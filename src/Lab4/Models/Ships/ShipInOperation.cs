using Itmo.ObjectOrientedProgramming.Lab4.Models.Points;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Ships;

public sealed class ShipInOperation
{
    private readonly ShipCore _core;

    internal ShipInOperation(string name, ShipCore core)
    {
        Name = name;
        _core = core;
    }

    public string Name { get; }

    public Ship Ship => _core.Ship;

    public Point? Location => _core.Location;

    public Point? Destination => _core.Jump?.Destination;

    public int? RemainingHealth => _core.RemainingHealth;

    public ShipStatus? Status => _core.State?.Status;

    public bool HasEscaped => _core.State is null;

    public bool IsInOperation => _core.State?.IsInOperation == true;

    internal bool IsOnPosition => _core.State?.IsOnPosition == true;

    internal bool IsInJump => _core.State?.IsInJump == true;

    internal ShipCore.Snapshot CreateSnapshot() => _core.CreateSnapshot();

    internal void RestoreSnapshot(ShipCore.Snapshot snapshot) => _core.RestoreSnapshot(snapshot);

    internal bool CanStartJump(int tick) => _core.State?.CanStartJump(_core, tick) == true;

    internal bool TryStartJump(Point destination, int distance, int tick)
        => _core.State?.TryStartJump(_core, destination, distance, tick) == true;

    internal bool BeginJump(int tick) => _core.State?.BeginJump(_core, tick) == true;

    internal bool CompleteJump(int tick) => _core.State?.CompleteJump(_core, tick) == true;

    internal bool TryDisruptEngine() => _core.State?.TryDisruptEngine(_core) == true;

    internal bool TryRestoreEngine(int tick) => _core.State?.TryRestoreEngine(_core, tick) == true;

    internal bool TryTakeDamage(int damage) => _core.State?.TryTakeDamage(_core, damage) == true;
}
