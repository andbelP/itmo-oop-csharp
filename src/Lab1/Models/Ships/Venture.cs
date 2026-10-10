namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Ships;

public record Venture : Ship
{
    public Venture() : base("Venture", 400m, 4m, 1000m)
    { }

    public override decimal? GetExtractionPerCycle(int cycleNumber)
    {
        return 100m;
    }
}
