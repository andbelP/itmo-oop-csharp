using Itmo.ObjectOrientedProgramming.Lab1.Models.Fleets;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.States;

public class FleetState
{
    public Fleet Fleet { get; }

    public decimal CurrentOccupiedSpace => ShipStates.Sum(p => p.OccupiedSpace);

    private List<ShipState> ShipStates { get; }

    public FleetState(Fleet fleet)
    {
        Fleet = fleet;
        ShipStates = fleet.Ships.Select(p => new ShipState(p)).ToList();
    }

    public decimal PerformMiningCycle(int cycleNumber)
    {
        decimal totalMined = 0;

        for (int i = 0; i < ShipStates.Count; i++)
        {
            ShipState current = ShipStates[i];
            decimal? currentMined = current.Ship.GetExtractionPerCycle(cycleNumber);
            if (currentMined is null)
            {
                continue;
            }

            bool isPlaced = Fleet.HoldingStrategy.PlaceOreToShip(currentMined.Value, i, ShipStates);
            if (isPlaced)
            {
                totalMined += currentMined.Value;
            }
        }

        return totalMined;
    }

    public void ClearHold()
    {
        foreach (ShipState shipState in ShipStates)
        {
            shipState.ClearHold();
        }
    }
}