namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Ships;

public abstract record Ship
{
    public string Name { get; }

    public int Speed { get; }

    public int Tonnage { get; }

    protected Ship(string name, int speed, int tonnage)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(speed);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tonnage);

        Name = name;
        Speed = speed;
        Tonnage = tonnage;
    }
}
