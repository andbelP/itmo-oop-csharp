using Itmo.ObjectOrientedProgramming.Lab1.Models.AsteroidBelts;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Fleets;
using Itmo.ObjectOrientedProgramming.Lab1.Models.PriceList;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Contracts;

public interface IContract
{
    AsteroidBelt Belt { get; }

    Fleet Fleet { get; }

    MineralPriceList PriceList { get; }

    decimal FlightDuration => Belt.DistanceToStation / Fleet.FleetSpeed;

    bool CanStartNewFlight(IReadOnlySimulationMetrics metrics);

    bool CanStartNewCycle(IReadOnlySimulationMetrics metrics);

    ContractValidationResult Validate();
}