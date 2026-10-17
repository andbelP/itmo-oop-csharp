namespace Itmo.ObjectOrientedProgramming.Lab1.Models.States;

public record SimulationProgress
{
    public decimal CurrentTime { get; }

    public decimal TotalExtractedOreVolume { get; }

    public SimulationProgress(decimal currentTime, decimal totalExtractedOrVolume)
    {
        if (currentTime < 0)
        {
            throw new ArgumentException("Current time cannot be negative");
        }

        if (totalExtractedOrVolume < 0)
        {
            throw new ArgumentException("Total extracted or volume cannot be negative");
        }

        CurrentTime = currentTime;
        TotalExtractedOreVolume = totalExtractedOrVolume;
    }
}
