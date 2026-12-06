namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Ships;

public sealed record VictimShip : Ship
{
    public int MaxHealth { get; }

    public long Price { get; }

    public VictimShip(string name, int speed, int tonnage, int maxHealth, long price)
        : base(name, speed, tonnage)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxHealth);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(price);

        MaxHealth = maxHealth;
        Price = price;
    }
}
