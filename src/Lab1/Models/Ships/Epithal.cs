namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Ships;

public record Epithal : Ship
{
    public Epithal() : base("Epithal", 3000m, 2m, 500)
    { }

    public override decimal? GetExtractionPerCycle(int cycleNumber)
    {
        return null;
    }
}