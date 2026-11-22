using Hassle.Free.Galactic.Api;
using Lab3.Models.Activities;

namespace Lab3.Calculations.MarketData.Adapters;

public sealed class CostIndexSourceAdapter : ICostIndexSource
{
    private readonly GalacticApiSource _api;

    public CostIndexSourceAdapter(GalacticApiSource api)
    {
        ArgumentNullException.ThrowIfNull(api);
        _api = api;
    }

    public decimal? FindCostIndex(int solarSystemId, ActivityKind activityKind)
    {
        string activityName;
        if (activityKind == ActivityKind.Manufacturing)
        {
            activityName = "manufacturing";
        }
        else if (activityKind == ActivityKind.Reaction)
        {
            activityName = "reaction";
        }
        else
        {
            throw new ArgumentOutOfRangeException(nameof(activityKind));
        }

        SystemCostIndicesResult result = _api.GetSystemCostIndices(solarSystemId);

        if (result is not SystemCostIndicesResult.Success success)
        {
            return null;
        }

        foreach (CostIndexDto index in success.CostIndices)
        {
            if (index.Activity == activityName)
            {
                return (decimal)index.CostIndex;
            }
        }

        return null;
    }
}
