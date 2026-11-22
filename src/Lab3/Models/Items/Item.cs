namespace Lab3.Models.Items;

public sealed record Item
{
    public Item(string name, int id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Name = name;
        Id = id;
    }

    public string Name { get; }

    public int Id { get; }
}