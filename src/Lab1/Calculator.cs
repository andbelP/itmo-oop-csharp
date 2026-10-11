using Itmo.ObjectOrientedProgramming.Lab1.Models.Contracts;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals;
using Itmo.ObjectOrientedProgramming.Lab1.Models.States;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Stations;

namespace Itmo.ObjectOrientedProgramming.Lab1;

/// <summary>
/// Класс реализующий процесс расчётов.
/// </summary>
public class Calculator
{
    public ContractResult Calculate(IContract contract, IStation station)
    {
        ContractValidationResult validationResult = contract.Validate();

        if (validationResult is ContractValidationResult.ResultFailure failure)
        {
            return new ContractResult.Rejected(failure.Message);
        }

        var state = new SimulationState(new FleetState(contract.Fleet), new StationState(station));
        int flightCount = 0;

        while (contract.CanStartNewFlight(state))
        {
            state.CurrentTime += contract.FlightDuration;
            decimal minedInFlight = ExecuteFlight(contract, state);
            state.CurrentTime += contract.FlightDuration;

            state.StationState.ProcessOre(contract.Belt.Ore, minedInFlight);
            state.FleetState.ClearHold();
            flightCount++;
        }

        decimal revenue = 0m;
        foreach (MineralStack mineralStack in state.StationState.MinedMinerals)
        {
            decimal price = contract.PriceList.GetPrices()[mineralStack.Mineral];
            revenue += price * mineralStack.Quantity;
        }

        decimal totalFleetBookingPerHour = contract.Fleet.Ships.Select(p => p.BookingCost).Sum();
        decimal totalRentPrice = totalFleetBookingPerHour * state.CurrentTime;
        decimal fee = station.Fee * revenue;
        decimal profit = revenue - totalRentPrice - fee;

        return new ContractResult.Completed(
            flightCount,
            state.CurrentTime,
            state.TotalExtractedOreVolume,
            state.StationState.MinedMinerals,
            state.StationState.RemainingUnits,
            revenue,
            totalRentPrice,
            fee,
            profit);
    }

    private decimal ExecuteFlight(IContract contract, SimulationState state)
    {
        int cycleNumber = 0;
        decimal minedInFlight = 0;
        while (contract.CanStartNewCycle(state))
        {
            decimal mined = state.FleetState.PerformMiningCycle(cycleNumber);
            if (mined == 0)
            {
                break;
            }

            state.AddOre(mined);
            minedInFlight += mined;

            cycleNumber++;
            state.CurrentTime++;
        }

        return minedInFlight;
    }
}