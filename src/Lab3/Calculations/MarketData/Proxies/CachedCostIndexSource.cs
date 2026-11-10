using Lab3.Models.Activities;

namespace Lab3.Calculations.MarketData.Proxies;

public sealed class CachedCostIndexSource : ICostIndexSource
{
    private readonly ICostIndexSource _source;
    private readonly Dictionary<CostIndexKey, decimal?> _indices = new();

    public CachedCostIndexSource(ICostIndexSource source)
    {
        ArgumentNullException.ThrowIfNull(source);
        _source = source;
    }

    public decimal? FindCostIndex(int solarSystemId, ActivityKind activityKind)
    {
        CostIndexKey key = new(solarSystemId, activityKind);

        if (!_indices.TryGetValue(key, out decimal? index))
        {
            index = _source.FindCostIndex(solarSystemId, activityKind);
            _indices.Add(key, index);
        }

        return index;
    }

    private record struct CostIndexKey(int SolarSystemId, ActivityKind ActivityKind);
}
