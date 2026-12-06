using Itmo.ObjectOrientedProgramming.Lab4.Models.Points;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

public abstract record TickEvent(int Tick, string ShipName)
{
    public sealed record MainTargetAssigned(int Tick, string ShipName) : TickEvent(Tick, ShipName);

    public sealed record DamageReceived(int Tick, string ShipName, int RemainingHealth, long Damage)
        : TickEvent(Tick, ShipName);

    public sealed record ShipDestroyed(int Tick, string ShipName) : TickEvent(Tick, ShipName);

    public sealed record AccelerationStarted(int Tick, string ShipName) : TickEvent(Tick, ShipName);

    public sealed record JumpStarted(int Tick, string ShipName) : TickEvent(Tick, ShipName);

    public sealed record JumpCompleted(int Tick, string ShipName, Point Destination, bool HasEscaped)
        : TickEvent(Tick, ShipName);

    public sealed record JumpSkipped(int Tick, string ShipName) : TickEvent(Tick, ShipName);

    public sealed record JumpOrderAccepted(int Tick, string ShipName, Point Destination, string? Squadron = null)
        : TickEvent(Tick, ShipName);

    public sealed record EngineDisrupted(int Tick, string ShipName, string Executor, bool InterruptedAcceleration)
        : TickEvent(Tick, ShipName);

    public sealed record DisruptionReleased(int Tick, string ShipName) : TickEvent(Tick, ShipName);

    public sealed record SquadronAssigned(int Tick, string ShipName, string Squadron, string PreviousSquadron)
        : TickEvent(Tick, ShipName);

    public sealed record SquadronLeaderAssigned(int Tick, string ShipName, string Squadron) : TickEvent(Tick, ShipName);

    public sealed record SquadronLeaderRemoved(int Tick, string ShipName, string Squadron) : TickEvent(Tick, ShipName);
}
