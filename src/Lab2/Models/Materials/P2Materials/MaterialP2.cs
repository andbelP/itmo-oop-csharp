namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P2Materials;

public record MaterialP2
{
    public string Name { get; }

    public MaterialP2(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
    }
}
