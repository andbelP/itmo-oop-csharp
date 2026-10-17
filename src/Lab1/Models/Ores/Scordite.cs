using Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Ores;

public record Scordite : Ore
{
    public Scordite() : base("Scordite", 0.15m, new List<MineralStack> { new MineralStack(new Tritanium(), 75), new MineralStack(new Pyerite(), 55) })
    { }
}