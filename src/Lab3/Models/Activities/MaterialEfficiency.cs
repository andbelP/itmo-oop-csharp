namespace Lab3.Models.Activities;

public readonly record struct MaterialEfficiency
{
    private const int MaximumPercentage = 10;
    private const decimal PercentageScale = 100m;

    public MaterialEfficiency(int percentage)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(percentage);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(percentage, MaximumPercentage);

        Percentage = percentage;
    }

    public int Percentage { get; }

    public decimal Multiplier => 1m - (Percentage / PercentageScale);
}