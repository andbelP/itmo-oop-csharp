using Lab3.Models.Activities;

namespace Lab3.Calculations.MarketData;

public interface ICostIndexSource
{
    decimal? FindCostIndex(int solarSystemId, ActivityKind activityKind);
}
