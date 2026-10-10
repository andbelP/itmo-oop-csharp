using Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Ores;

public abstract record Ore
{
    public string Name { get; }

    public decimal UnitVolume { get; }

    public IReadOnlyList<MineralStack> Outputs { get; }

    protected Ore(string name, decimal unitVolume, IEnumerable<MineralStack> outputs)
    {
        Name = name;
        UnitVolume = unitVolume;
        Outputs = new List<MineralStack>(outputs);
    }
}