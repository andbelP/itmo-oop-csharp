using Lab3.Models.Items;
using System.Collections.Immutable;

namespace Lab3.Models.Activities;

public sealed class ReactionActivity : Activity
{
    public override ActivityKind Kind => ActivityKind.Reaction;

    public override IReadOnlyList<ItemStack> CalculateMaterials(
        IReadOnlyList<ItemStack> materialsPerRun,
        int runs,
        decimal materialBonus)
    {
        ArgumentNullException.ThrowIfNull(materialsPerRun);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(runs);
        ArgumentOutOfRangeException.ThrowIfNegative(materialBonus);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(materialBonus, 1m);

        return materialsPerRun
            .Select(material => new ItemStack(material.Item, checked(runs * material.Quantity)))
            .ToImmutableArray();
    }
}
