namespace Lab3.Calculations.MarketData.Decorators;

public sealed class LoggingMarketPriceSource : IMarketPriceSource
{
    private readonly IMarketPriceSource _source;
    private readonly MarketDataJournal _journal;

    public LoggingMarketPriceSource(IMarketPriceSource source, MarketDataJournal journal)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(journal);

        _source = source;
        _journal = journal;
    }

    public decimal? FindPrice(int itemId)
    {
        _journal.AddEntry($"Market price for item {itemId}");
        return _source.FindPrice(itemId);
    }
}
