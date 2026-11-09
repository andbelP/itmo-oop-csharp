namespace Lab3.Models.Items;

public sealed record ItemStack
{
    public ItemStack(Item item, int quantity)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

        Item = item;
        Quantity = quantity;
    }

    public Item Item { get; }

    public int Quantity { get; }
}