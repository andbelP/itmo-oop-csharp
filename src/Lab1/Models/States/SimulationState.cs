namespace Itmo.ObjectOrientedProgramming.Lab1.Models.States;

public class SimulationState
{
    public FleetState FleetState { get; }

    public StationState StationState { get; }

    public decimal CurrentTime { get; private set; } = 0;

    public decimal TotalExtractedOreVolume { get; private set; } = 0;

    public SimulationProgress Progress => new SimulationProgress(CurrentTime, TotalExtractedOreVolume);

    public SimulationState(FleetState fleetState, StationState stationState)
    {
        FleetState = fleetState;
        StationState = stationState;
    }

    public void IncreaseTime(decimal duration)
    {
        if (duration < 0)
        {
            throw new ArgumentException("Time duration cannot be negative.");
        }

        CurrentTime += duration;
    }

    public void AddOre(decimal volume)
    {
        if (volume < 0)
        {
            throw new ArgumentException("Volume cannot be negative.");
        }

        TotalExtractedOreVolume += volume;
    }
}