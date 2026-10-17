using Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.PriceList;

public class MineralPriceList
{
    private readonly Dictionary<Mineral, decimal> _prices = new();

    public MineralPriceList Add(Mineral mineral, decimal price)
    {
        if (mineral is null)
        {
            throw new ArgumentException("Mineral cannot be null.");
        }

        if (price <= 0)
        {
            throw new ArgumentException("Price must be positive.");
        }

        _prices[mineral] = price;
        return this;
    }

    public MineralPriceList Remove(Mineral mineral)
    {
        if (mineral is null)
        {
            throw new ArgumentException("Mineral cannot be null.");
        }

        _prices.Remove(mineral);
        return this;
    }

    public bool ContainsPrice(Mineral mineral)
    {
        return _prices.ContainsKey(mineral);
    }

    public decimal GetPrice(Mineral mineral)
    {
        if (!_prices.TryGetValue(mineral, out decimal price))
        {
            throw new ArgumentException($"Price for mineral {mineral.Name} is not specified.");
        }

        return price;
    }

    public decimal CalculateRevenue(IEnumerable<MineralStack> minerals)
    {
        return minerals.Sum(stack => GetPrice(stack.Mineral) * stack.Quantity);
    }
}