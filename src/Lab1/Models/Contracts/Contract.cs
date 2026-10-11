using Itmo.ObjectOrientedProgramming.Lab1.Models.AsteroidBelts;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Fleets;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals;
using Itmo.ObjectOrientedProgramming.Lab1.Models.PriceList;
using Itmo.ObjectOrientedProgramming.Lab1.Models.States;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Contracts;

public abstract record Contract : IContract
{
    public AsteroidBelt Belt { get; }

    public Fleet Fleet { get; }

    public MineralPriceList PriceList { get; }

    public decimal FlightDuration => Belt.DistanceToStation / Fleet.FleetSpeed;

    public abstract bool CanStartNewFlight(IReadOnlySimulationMetrics metrics);

    public abstract bool CanStartNewCycle(IReadOnlySimulationMetrics metrics);

    protected Contract(AsteroidBelt belt, Fleet fleet, MineralPriceList priceList)
    {
        Belt = belt;
        Fleet = fleet;
        PriceList = priceList;
    }

    public virtual ContractValidationResult Validate()
    {
        foreach (MineralStack ore in Belt.Ore.Outputs)
        {
            if (!PriceList.GetPrices().ContainsKey(ore.Mineral))
            {
                return new ContractValidationResult.ResultFailure("Price list doesn't contain mineral " + ore.Mineral);
            }
        }

        FleetState fleetState = new(Fleet);

        if (fleetState.PerformMiningCycle(0) == 0m)
        {
            return new ContractValidationResult.ResultFailure("Fleet can't mine ore in first cycle");
        }

        return new ContractValidationResult.ResultSuccess();
    }
}