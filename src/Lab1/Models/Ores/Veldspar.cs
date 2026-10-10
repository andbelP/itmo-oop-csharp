using Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Ores;

public record Veldspar : Ore
{
    public Veldspar() : base("Veldspar", 0.1m, new List<MineralStack> { new MineralStack(new Tritanium(), 200) })
    { }
}