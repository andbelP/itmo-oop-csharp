namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P0Materials;

public record MaterialP0Stack
{
    public MaterialP0 Material { get; }

    public decimal Quantity { get; }

    public MaterialP0Stack(MaterialP0 material, decimal quantity)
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
