using Lab3.Models.Activities;
using Lab3.Models.Items;
using System.Collections.Immutable;

namespace Lab3.Models.Plans;

public sealed class Plan
{
    public Plan(
        Item product,
        int outputPerRun,
        IEnumerable<ItemStack> materials,
        decimal baseDuration,
        decimal baseCost,
        IActivity activity)
    {
        ArgumentNullException.ThrowIfNull(product);
        ArgumentNullException.ThrowIfNull(materials);
        ArgumentNullException.ThrowIfNull(activity);

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(outputPerRun);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(baseDuration);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(baseCost);

        var materialsCopy = materials.ToImmutableArray();

        if (materialsCopy.Any(material => material is null))
        {
            throw new ArgumentException("Plan materials cannot contain null entries.", nameof(materials));
        }

        Product = product;
        OutputPerRun = outputPerRun;
        Materials = materialsCopy;
        BaseDuration = baseDuration;
        BaseCost = baseCost;
        Activity = activity;
    }

    public Item Product { get; }

    public int OutputPerRun { get; }

    public IReadOnlyList<ItemStack> Materials { get; }

    public decimal BaseDuration { get; }

    public decimal BaseCost { get; }

    public IActivity Activity { get; }
}