using Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Ores;

public abstract record Ore
{
    public string Name { get; }

    public decimal UnitVolume { get; }

    public IReadOnlyList<MineralStack> Outputs { get; }

    protected Ore(string name, decimal unitVolume, IEnumerable<MineralStack> outputs)
    {
        if (name is null)
        {
            throw new ArgumentException("Ore name cannot be null", nameof(name));
        }

        if (unitVolume <= 0)
        {
            throw new ArgumentException("Ore unitVolume must be positive number", nameof(unitVolume));
        }

        if (outputs is null)
        {
            throw new ArgumentException("Ore outputs cannot be null", nameof(outputs));
        }

        Name = name;
        UnitVolume = unitVolume;
        Outputs = new List<MineralStack>(outputs);
    }
}