namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Contracts;

public interface IReadOnlySimulationMetrics
{
    decimal CurrentTime { get; }

    decimal TotalExtractedOreVolume { get; }
}