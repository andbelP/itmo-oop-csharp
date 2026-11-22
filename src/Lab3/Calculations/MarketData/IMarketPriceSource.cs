namespace Lab3.Calculations.MarketData;

public interface IMarketPriceSource
{
    decimal? FindPrice(int itemId);
}
