namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Contracts;

public interface IReadOnlySimulationMetrics
{
    decimal CurrentTime { get; }

    decimal FlightDuration { get; }

    decimal TotalExtractedVolume { get; }
}