namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals;

public record MineralStack
{
    public Mineral Mineral { get; }

    public int Quantity { get; }

    public MineralStack(Mineral mineral, int quantity)
    {
        if (mineral is null)
        {
            throw new ArgumentNullException(nameof(mineral), "Mineral cannot be null.");
        }

        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be positive.");
        }

        Mineral = mineral;
        Quantity = quantity;
    }
}