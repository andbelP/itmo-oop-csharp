using Lab3.Models.Items;

namespace Lab3.Calculations;

public interface IProductionCalculator
{
    CalculationResult Calculate(ItemStack target, IReadOnlyCollection<ProductionAssignment> productionAssignments);
}