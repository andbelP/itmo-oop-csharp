using Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.PriceList;

public class MineralPriceList
{
    private Dictionary<Mineral, decimal> Prices { get; } = new();

    public MineralPriceList Add(Mineral mineral, decimal price)
    {
        Prices[mineral] = price;
        return this;
    }

    public MineralPriceList Remove(Mineral mineral)
    {
        Prices.Remove(mineral);
        return this;
    }

    public IReadOnlyDictionary<Mineral, decimal> GetPrices() => Prices;
}