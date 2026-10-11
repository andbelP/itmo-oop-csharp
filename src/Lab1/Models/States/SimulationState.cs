using Itmo.ObjectOrientedProgramming.Lab1.Models.Contracts;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.States;

public class SimulationState : IReadOnlySimulationMetrics
{
    public FleetState FleetState { get; }

    public StationState StationState { get; }

    public decimal CurrentTime { get; set; } = 0;

    public decimal TotalExtractedOreVolume { get; private set; } = 0;

    public SimulationState(FleetState fleetState, StationState stationState)
    {
        FleetState = fleetState;
        StationState = stationState;
    }

    public void AddOre(decimal volume)
    {
        TotalExtractedOreVolume += volume;
    }
}