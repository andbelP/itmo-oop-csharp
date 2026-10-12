using Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.PriceList;

public class MineralPriceList
{
    private Dictionary<Mineral, decimal> Prices { get; } = new();

    public MineralPriceList Add(Mineral mineral, decimal price)
    {
        if (mineral is null)
        {
            throw new ArgumentNullException(nameof(mineral), "Mineral cannot be null.");
        }

        if (price <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price), "Price must be positive.");
        }

        Prices[mineral] = price;
        return this;
    }

    public MineralPriceList Remove(Mineral mineral)
    {
        if (mineral is null)
        {
            throw new ArgumentNullException(nameof(mineral), "Mineral cannot be null.");
        }

        Prices.Remove(mineral);
        return this;
    }

    public bool ContainsPrice(Mineral mineral)
    {
        return Prices.ContainsKey(mineral);
    }

    public decimal GetPrice(Mineral mineral)
    {
        if (!Prices.TryGetValue(mineral, out decimal price))
        {
            throw new InvalidOperationException($"Price for mineral {mineral.Name} is not specified.");
        }

        return price;
    }

    public decimal CalculateRevenue(IEnumerable<MineralStack> minerals)
    {
        return minerals.Sum(stack => GetPrice(stack.Mineral) * stack.Quantity);
    }
}