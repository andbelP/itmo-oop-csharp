namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P0Materials;

public record MaterialP0
{
    public string Name { get; }

    public MaterialP0(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
    }
}
