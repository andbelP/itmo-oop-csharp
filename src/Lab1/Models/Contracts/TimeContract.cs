using Itmo.ObjectOrientedProgramming.Lab1.Models.AsteroidBelts;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Fleets;
using Itmo.ObjectOrientedProgramming.Lab1.Models.PriceList;
using Itmo.ObjectOrientedProgramming.Lab1.Models.States;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Contracts;

public record TimeContract : Contract
{
    private const decimal MiningCycleDuration = 1m;

    private readonly decimal _contractDuration;

    public override bool CanStartNewFlight(SimulationProgress metrics)
    {
        return metrics.CurrentTime + FlightDuration + MiningCycleDuration + FlightDuration < _contractDuration;
    }

    public override bool CanStartNewCycle(SimulationProgress metrics)
    {
        return metrics.CurrentTime + FlightDuration + MiningCycleDuration <= _contractDuration;
    }

    public TimeContract(AsteroidBelt belt, Fleet fleet, MineralPriceList priceList, decimal contractDuration) : base(belt, fleet, priceList)
    {
        if (contractDuration <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(contractDuration), "Contract duration must be positive");
        }

        _contractDuration = contractDuration;
    }

    public override ContractValidationResult Validate()
    {
        ContractValidationResult baseValidationResult = base.Validate();
        if (baseValidationResult is ContractValidationResult.ResultFailure)
        {
            return baseValidationResult;
        }

        if (FlightDuration + MiningCycleDuration + FlightDuration > _contractDuration)
        {
            return new ContractValidationResult.ResultFailure("Not enough time");
        }

        return new ContractValidationResult.ResultSuccess();
    }
}