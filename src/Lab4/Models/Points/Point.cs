namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Points;

public sealed record Point
{
    public string Name { get; }

    public Point(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Name = name;
    }
}
