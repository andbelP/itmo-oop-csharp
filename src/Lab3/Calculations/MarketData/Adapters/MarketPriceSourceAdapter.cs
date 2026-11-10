using Hassle.Free.Galactic.Api;

namespace Lab3.Calculations.MarketData.Adapters;

public sealed class MarketPriceSourceAdapter : IMarketPriceSource
{
    private readonly MarketApiClient _client;
    private readonly int _retryDelayMilliseconds;

    public MarketPriceSourceAdapter(MarketApiClient client, int retryDelayMilliseconds)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentOutOfRangeException.ThrowIfNegative(retryDelayMilliseconds);

        _client = client;
        _retryDelayMilliseconds = retryDelayMilliseconds;
    }

    public decimal? FindPrice(int itemId)
    {
        MarketPriceResult result;
        while (true)
        {
            try
            {
                result = _client.GetMarketPrice(itemId);
                break;
            }
            catch (GalacticServiceUnavailableException)
            {
                Thread.Sleep(_retryDelayMilliseconds);
            }
        }

        if (result is MarketPriceResult.Success success)
        {
            return (decimal)success.AveragePrice;
        }

        return null;
    }
}
