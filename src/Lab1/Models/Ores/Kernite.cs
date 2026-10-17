using Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Ores;

public record Kernite : Ore
{
    public Kernite() : base("Kernite", 1.2m, new List<MineralStack> { new MineralStack(new Mexallon(), 30), new MineralStack(new Isogen(), 60) })
    { }
}