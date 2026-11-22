using Lab3.Models.Items;

namespace Lab3.Models.Activities;

public abstract class Activity : IActivity
{
    public abstract ActivityKind Kind { get; }

    public abstract IReadOnlyList<ItemStack> CalculateMaterials(
        IReadOnlyList<ItemStack> materialsPerRun,
        int runs,
        decimal materialBonus);

    public virtual decimal CalculateDuration(decimal baseDuration, int runs, decimal timeBonus)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(baseDuration);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(runs);
        ArgumentOutOfRangeException.ThrowIfNegative(timeBonus);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(timeBonus, 1m);

        return runs * baseDuration * (1m - timeBonus);
    }

    public virtual decimal CalculateCost(decimal baseCost, int runs, decimal costIndex, decimal costBonus)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(baseCost);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(runs);
        ArgumentOutOfRangeException.ThrowIfNegative(costIndex);
        ArgumentOutOfRangeException.ThrowIfNegative(costBonus);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(costBonus, 1m);

        return runs * baseCost * costIndex * (1m - costBonus);
    }
}
