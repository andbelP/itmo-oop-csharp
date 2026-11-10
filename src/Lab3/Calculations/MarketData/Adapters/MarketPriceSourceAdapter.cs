using Hassle.Free.Galactic.Api;

namespace Lab3.Calculations.MarketData.Adapters;

public sealed class MarketPriceSourceAdapter : IMarketPriceSource
{
    private readonly GalacticApiSource _api;

    public MarketPriceSourceAdapter(GalacticApiSource api)
    {
        ArgumentNullException.ThrowIfNull(api);
        _api = api;
    }

    public decimal? FindPrice(int itemId)
    {
        MarketPriceResult result = _api.GetMarketPrice(itemId);

        if (result is MarketPriceResult.Success success)
        {
            return (decimal)success.AveragePrice;
        }

        return null;
    }
}
