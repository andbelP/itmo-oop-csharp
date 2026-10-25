namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P2Materials;

public record MaterialP2Stack
{
    public MaterialP2 Material { get; }

    public int Quantity { get; }

    public MaterialP2Stack(MaterialP2 material, int quantity)
    {
        ArgumentNullException.ThrowIfNull(material);
        if (quantity < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be non-negative.");
        }

        Material = material;
        Quantity = quantity;
    }
}
