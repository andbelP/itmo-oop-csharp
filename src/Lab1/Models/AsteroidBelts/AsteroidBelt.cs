using Itmo.ObjectOrientedProgramming.Lab1.Models.Ores;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.AsteroidBelts;

public record AsteroidBelt
{
    public string Name { get; }

    public decimal DistanceToStation { get; }

    public Ore Ore { get; }

    public AsteroidBelt(string name, decimal distanceToStation, Ore ore)
    {
        if (name is null)
            throw new ArgumentException("Belt name cannot be null", nameof(name));
        if (distanceToStation <= 0)
            throw new ArgumentException("Distance to station must be positive", nameof(distanceToStation));
        if (ore is null)
            throw new ArgumentException("Ore cannot be null", nameof(ore));

        Name = name;
        DistanceToStation = distanceToStation;
        Ore = ore;
    }
}