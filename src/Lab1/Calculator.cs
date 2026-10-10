using Itmo.ObjectOrientedProgramming.Lab1.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Contracts;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Fleets;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Ships;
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

        var state = new SimulationState(new FleetState(contract.Fleet.Ships, contract.Fleet), new StationState(station));

        while (contract.CanStartNewFlight(state))
        {
            ExecuteFlight(contract, state);
            state.CurrentTime += contract.FlightDuration * 2;
        }

    }

    private void ExecuteFlight(IContract contract, SimulationState state)
    {
        int cycleNumber = 1;
        while (contract.CanStartNewCycle(state))
        {
            decimal mined = state.FleetState.PerformMiningCycle(cycleNumber);
            if (mined == 0)
            {
                break;
            }

            cycleNumber++;
            state.CurrentTime++;
        }

        // обработать руду
    }
}