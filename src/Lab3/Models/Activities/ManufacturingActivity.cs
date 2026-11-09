using Lab3.Models.Items;
using Lab3.Models.Plans;
using System.Collections.Immutable;

namespace Lab3.Models.Activities;

public sealed class ManufacturingActivity : Activity
{
    private readonly MaterialEfficiency _materialEfficiency;

    public ManufacturingActivity(int materialEfficiency)
    {
        _materialEfficiency = new MaterialEfficiency(materialEfficiency);
    }

    public int MaterialEfficiency => _materialEfficiency.Percentage;

    public override ActivityKind Kind => ActivityKind.Manufacturing;

    public override IReadOnlyList<ItemStack> CalculateMaterials(Plan plan, int runs, decimal materialBonus)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(runs);
        ArgumentOutOfRangeException.ThrowIfNegative(materialBonus);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(materialBonus, 1m);

        decimal efficiencyFactor = _materialEfficiency.Multiplier;
        decimal facilityFactor = 1m - materialBonus;
        var materials = new List<ItemStack>();

        foreach (ItemStack material in plan.Materials)
        {
            decimal quantityPerRun = material.Quantity;
            decimal required = runs * quantityPerRun * efficiencyFactor * facilityFactor;
            int quantity = decimal.ToInt32(Math.Max(runs, Math.Ceiling(required)));
            materials.Add(new ItemStack(material.Item, quantity));
        }

        return materials.ToImmutableArray();
    }
}