namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Ships;

public record Prospect : Ship
{
    public Prospect() : base("Prospect", 1000m, 5m, 1500m)
    { }

    public override decimal? GetExtractionPerCycle(int cycleNumber)
    {
        if (cycleNumber == 0)
        {
            return 75m;
        }

        return 150m;
    }
}