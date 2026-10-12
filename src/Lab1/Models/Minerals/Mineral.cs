namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals;

public abstract record Mineral
{
    public string Name { get; }

    protected Mineral(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Mineral name cannot be null or whitespace.", nameof(name));
        }

        Name = name;
    }
}