using Itmo.ObjectOrientedProgramming.Lab1.Models.AsteroidBelts;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Fleets;
using Itmo.ObjectOrientedProgramming.Lab1.Models.PriceList;
using Itmo.ObjectOrientedProgramming.Lab1.Models.States;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Contracts;

public record VolumeContract : Contract
{
    private readonly decimal _volume;

    public override bool CanStartNewFlight(SimulationProgress metrics)
    {
        return metrics.TotalExtractedOreVolume < _volume;
    }

    public override bool CanStartNewCycle(SimulationProgress metrics)
    {
        return metrics.TotalExtractedOreVolume < _volume;
    }

    public VolumeContract(AsteroidBelt belt, Fleet fleet, MineralPriceList priceList, decimal volume) : base(belt, fleet, priceList)
    {
        if (volume <= 0)
        {
            throw new ArgumentException("Contract volume must be positive", nameof(volume));
        }

        _volume = volume;
    }
}