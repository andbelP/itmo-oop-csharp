namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P1Materials;

public record MaterialP1Stack
{
    public MaterialP1 Material { get; }

    public int Quantity { get; }

    public MaterialP1Stack(MaterialP1 material, int quantity)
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
