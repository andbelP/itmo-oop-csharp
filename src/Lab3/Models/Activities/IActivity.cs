using Lab3.Models.Items;
using Lab3.Models.Plans;

namespace Lab3.Models.Activities;

public interface IActivity
{
    ActivityKind Kind { get; }

    IReadOnlyList<ItemStack> CalculateMaterials(Plan plan, int runs, decimal materialBonus);

    decimal CalculateDuration(Plan plan, int runs, decimal timeBonus);

    decimal CalculateCost(Plan plan, int runs, decimal costIndex, decimal costBonus);
}