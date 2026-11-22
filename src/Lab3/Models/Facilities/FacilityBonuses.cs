using Lab3.Models.Activities;

namespace Lab3.Models.Facilities;

public sealed record FacilityBonuses
{
    public FacilityBonuses(ActivityKind activityKind, decimal material, decimal time, decimal cost)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(material);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(material, 1m);
        ArgumentOutOfRangeException.ThrowIfNegative(time);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(time, 1m);
        ArgumentOutOfRangeException.ThrowIfNegative(cost);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(cost, 1m);

        ActivityKind = activityKind;
        Material = material;
        Time = time;
        Cost = cost;
    }

    public ActivityKind ActivityKind { get; }

    public decimal Material { get; }

    public decimal Time { get; }

    public decimal Cost { get; }
}