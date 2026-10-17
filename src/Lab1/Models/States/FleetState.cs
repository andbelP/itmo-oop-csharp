using Itmo.ObjectOrientedProgramming.Lab1.Models.Fleets;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.States;

public class FleetState
{
    public Fleet Fleet { get; }

    public decimal CurrentOccupiedSpace => _shipStates.Sum(p => p.OccupiedSpace);

    private readonly List<ShipState> _shipStates;

    public FleetState(Fleet fleet)
    {
        Fleet = fleet;
        _shipStates = fleet.Ships.Select(p => new ShipState(p)).ToList();
    }

    public decimal PerformMiningCycle(int cycleNumber)
    {
        decimal totalMined = 0;

        for (int i = 0; i < _shipStates.Count; i++)
        {
            ShipState current = _shipStates[i];
            decimal currentMined = current.Ship.GetExtractionPerCycle(cycleNumber);
            if (currentMined <= 0)
            {
                continue;
            }

            bool isPlaced = Fleet.HoldingStrategy.PlaceOreToShip(currentMined, i, _shipStates);
            if (isPlaced)
            {
                totalMined += currentMined;
            }
        }

        return totalMined;
    }

    public void ClearHold()
    {
        foreach (ShipState shipState in _shipStates)
        {
            shipState.ClearHold();
        }
    }
}