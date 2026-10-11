using Itmo.ObjectOrientedProgramming.Lab1.Models.AsteroidBelts;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Fleets;
using Itmo.ObjectOrientedProgramming.Lab1.Models.PriceList;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Contracts;

public record TimeContract : Contract
{
    private readonly int _contractDuration = 0;

    public override bool CanStartNewFlight(IReadOnlySimulationMetrics metrics)
    {
        return metrics.CurrentTime + FlightDuration + 1 + FlightDuration < _contractDuration;
    }

    public override bool CanStartNewCycle(IReadOnlySimulationMetrics metrics)
    {
        return metrics.CurrentTime + FlightDuration + 1 <= _contractDuration;
    }

    public TimeContract(AsteroidBelt belt, Fleet fleet, MineralPriceList priceList, int contractDuration) : base(belt, fleet, priceList)
    {
        if (contractDuration <= 0)
        {
            throw new ArgumentException("Contract duration must be positive", nameof(contractDuration));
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

        if (FlightDuration + 1 + FlightDuration > _contractDuration)
        {
            return new ContractValidationResult.ResultFailure("Not enough time");
        }

        return new ContractValidationResult.ResultSuccess();
    }
}