using Lab3.Models.Items;
using Lab3.Models.Plans;

namespace Lab3.Models.Activities;

public abstract class Activity : IActivity
{
    public abstract ActivityKind Kind { get; }

    public abstract IReadOnlyList<ItemStack> CalculateMaterials(Plan plan, int runs, decimal materialBonus);

    public virtual decimal CalculateDuration(Plan plan, int runs, decimal timeBonus)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(runs);
        ArgumentOutOfRangeException.ThrowIfNegative(timeBonus);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(timeBonus, 1m);

        return runs * plan.BaseDuration * (1m - timeBonus);
    }

    public virtual decimal CalculateCost(Plan plan, int runs, decimal costIndex, decimal costBonus)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(runs);
        ArgumentOutOfRangeException.ThrowIfNegative(costIndex);
        ArgumentOutOfRangeException.ThrowIfNegative(costBonus);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(costBonus, 1m);

        return runs * plan.BaseCost * costIndex * (1m - costBonus);
    }
}