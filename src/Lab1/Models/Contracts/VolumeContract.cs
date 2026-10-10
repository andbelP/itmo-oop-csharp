using Itmo.ObjectOrientedProgramming.Lab1.Models.AsteroidBelts;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Fleets;
using Itmo.ObjectOrientedProgramming.Lab1.Models.PriceList;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Contracts;

public record VolumeContract : Contract
{
    private readonly decimal _volume;

    public override bool CanStartNewFlight(IReadOnlySimulationMetrics metrics)
    {
        return metrics.TotalExtractedVolume < _volume;
    }

    public override bool CanStartNewCycle(IReadOnlySimulationMetrics metrics)
    {
        return metrics.TotalExtractedVolume < _volume;
    }

    public VolumeContract(AsteroidBelt belt, Fleet fleet, MineralPriceList priceList, decimal volume) : base(belt, fleet, priceList)
    {
        _volume = volume;
    }
}