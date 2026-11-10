namespace Lab3.Calculations.MarketData.Proxies;

public sealed class CachedMarketPriceSource : IMarketPriceSource
{
    private readonly IMarketPriceSource _source;
    private readonly Dictionary<int, decimal?> _prices = new();

    public CachedMarketPriceSource(IMarketPriceSource source)
    {
        ArgumentNullException.ThrowIfNull(source);
        _source = source;
    }

    public decimal? FindPrice(int itemId)
    {
        if (!_prices.TryGetValue(itemId, out decimal? price))
        {
            price = _source.FindPrice(itemId);
            _prices.Add(itemId, price);
        }

        return price;
    }
}
