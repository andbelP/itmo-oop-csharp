using Lab3.Models.Activities;

namespace Lab3.Calculations.MarketData.Decorators;

public sealed class LoggingCostIndexSource : ICostIndexSource
{
    private readonly ICostIndexSource _source;
    private readonly MarketDataJournal _journal;

    public LoggingCostIndexSource(ICostIndexSource source, MarketDataJournal journal)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(journal);

        _source = source;
        _journal = journal;
    }

    public decimal? FindCostIndex(int solarSystemId, ActivityKind activityKind)
    {
        _journal.AddEntry($"Cost index for {activityKind} in solar system {solarSystemId}");
        return _source.FindCostIndex(solarSystemId, activityKind);
    }
}
