using Itmo.ObjectOrientedProgramming.Lab4.Models.Ships;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Polygons;

public sealed class OperationResult
{
    internal OperationResult(int duration, IReadOnlyList<ShipInOperation> victims)
    {
        ShipInOperation[] destroyed = victims.Where(victim => !victim.HasEscaped).ToArray();
        Destroyed = destroyed.Select(victim => victim.Name).ToList().AsReadOnly();
        Escaped = victims.Where(victim => victim.HasEscaped).Select(victim => victim.Name).ToList().AsReadOnly();
        Damage = destroyed.Sum(victim => ((VictimShip)victim.Ship).Price);
        Duration = duration;
    }

    public IReadOnlyList<string> Destroyed { get; }

    public IReadOnlyList<string> Escaped { get; }

    public long Damage { get; }

    public int Duration { get; }
}
