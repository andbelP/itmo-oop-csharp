using Hassle.Free.Galactic.Api;

namespace Lab3.Calculations.MarketData.Adapters;

public sealed class GalacticApiSource
{
    private readonly MarketApiClient _market;
    private readonly IndustryApiClient _industry;
    private readonly int _retryDelayMilliseconds;

    public GalacticApiSource(MarketApiClient market, IndustryApiClient industry, int retryDelayMilliseconds)
    {
        ArgumentNullException.ThrowIfNull(market);
        ArgumentNullException.ThrowIfNull(industry);
        ArgumentOutOfRangeException.ThrowIfNegative(retryDelayMilliseconds);

        _market = market;
        _industry = industry;
        _retryDelayMilliseconds = retryDelayMilliseconds;
    }

    public MarketPriceResult GetMarketPrice(int itemId)
    {
        while (true)
        {
            try
            {
                return _market.GetMarketPrice(itemId);
            }
            catch (GalacticServiceUnavailableException)
            {
                Thread.Sleep(_retryDelayMilliseconds);
            }
        }
    }

    public SystemCostIndicesResult GetSystemCostIndices(int solarSystemId)
    {
        while (true)
        {
            try
            {
                return _industry.GetSystemCostIndices(solarSystemId);
            }
            catch (GalacticServiceUnavailableException)
            {
                Thread.Sleep(_retryDelayMilliseconds);
            }
        }
    }
}
