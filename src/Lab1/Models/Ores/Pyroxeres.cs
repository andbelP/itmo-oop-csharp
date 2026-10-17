using Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Ores;

public record Pyroxeres : Ore
{
    public Pyroxeres() : base("Pyroxeres", 0.3m, new List<MineralStack> { new MineralStack(new Pyerite(), 45), new MineralStack(new Mexallon(), 15) })
    { }
}