using Lab3.Models.Items;
using Lab3.Models.Plans;
using System.Collections.Immutable;

namespace Lab3.Models.Activities;

public sealed class ReactionActivity : Activity
{
    public override ActivityKind Kind => ActivityKind.Reaction;

    public override IReadOnlyList<ItemStack> CalculateMaterials(Plan plan, int runs, decimal materialBonus)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(runs);
        ArgumentOutOfRangeException.ThrowIfNegative(materialBonus);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(materialBonus, 1m);

        return plan.Materials
            .Select(material => new ItemStack(material.Item, checked(runs * material.Quantity)))
            .ToImmutableArray();
    }
}