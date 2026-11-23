namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Ships;

public sealed record VictimShip : Ship
{
    public int Health { get; }

    public long Price { get; }

    public VictimShip(string name, int speed, int tonnage, int health, long price)
        : base(name, speed, tonnage)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(health);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(price);

        Health = health;
        Price = price;
    }
}
