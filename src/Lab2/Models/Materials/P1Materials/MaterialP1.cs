namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P1Materials;

public record MaterialP1
{
    public string Name { get; }

    public MaterialP1(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
    }
}
