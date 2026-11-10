using Hassle.Free.Galactic.Api;
using Lab3.Models.Activities;

namespace Lab3.Calculations.MarketData.Adapters;

public sealed class CostIndexSourceAdapter : ICostIndexSource
{
    private readonly IndustryApiClient _client;
    private readonly int _retryDelayMilliseconds;

    public CostIndexSourceAdapter(IndustryApiClient client, int retryDelayMilliseconds)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentOutOfRangeException.ThrowIfNegative(retryDelayMilliseconds);

        _client = client;
        _retryDelayMilliseconds = retryDelayMilliseconds;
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

        SystemCostIndicesResult result;
        while (true)
        {
            try
            {
                result = _client.GetSystemCostIndices(solarSystemId);
                break;
            }
            catch (GalacticServiceUnavailableException)
            {
                Thread.Sleep(_retryDelayMilliseconds);
            }
        }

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
