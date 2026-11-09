using Lab3.Models.Items;

namespace Lab3.Calculations;

public abstract record CalculationResult
{
    public sealed record Success(
        decimal TotalCost,
        decimal WorkCost,
        decimal DurationMinutes,
        IReadOnlyCollection<ItemStack> Purchases) : CalculationResult;

    public sealed record Failure(string Reason) : CalculationResult;
}