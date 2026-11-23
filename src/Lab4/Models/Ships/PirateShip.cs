namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Ships;

public sealed record PirateShip : Ship
{
    public int DamagePerTick { get; }

    public bool CanDisruptEngines { get; }

    public PirateShip(string name, int speed, int tonnage, int damagePerTick, bool canDisruptEngines)
        : base(name, speed, tonnage)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(damagePerTick);

        DamagePerTick = damagePerTick;
        CanDisruptEngines = canDisruptEngines;
    }
}
