using Itmo.ObjectOrientedProgramming.Lab1.Models.AsteroidBelts;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Fleets;
using Itmo.ObjectOrientedProgramming.Lab1.Models.PriceList;
using Itmo.ObjectOrientedProgramming.Lab1.Models.States;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Contracts;

public interface IContract
{
    AsteroidBelt Belt { get; }

    Fleet Fleet { get; }

    MineralPriceList PriceList { get; }

    decimal FlightDuration => Belt.DistanceToStation / Fleet.FleetSpeed;

    bool CanStartNewFlight(SimulationProgress metrics);

    bool CanStartNewCycle(SimulationProgress metrics);

    ContractValidationResult Validate();
}