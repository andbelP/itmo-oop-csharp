using Lab3.Models.Items;

namespace Lab3.Models.Activities;

public interface IActivity
{
    ActivityKind Kind { get; }

    IReadOnlyList<ItemStack> CalculateMaterials(IReadOnlyList<ItemStack> materialsPerRun, int runs, decimal materialBonus);

    decimal CalculateDuration(decimal baseDuration, int runs, decimal timeBonus);

    decimal CalculateCost(decimal baseCost, int runs, decimal costIndex, decimal costBonus);
}
