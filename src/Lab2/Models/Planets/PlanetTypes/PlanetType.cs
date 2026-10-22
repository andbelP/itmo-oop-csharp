using Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P0Materials;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Planets.PlanetTypes;

public abstract record PlanetType
{
    public string Name { get; }

    public IReadOnlyDictionary<MaterialP0, decimal> MaterialAbundance { get; }

    protected PlanetType(string name, IReadOnlyDictionary<MaterialP0, decimal> materialAbundance)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(materialAbundance);

        foreach (KeyValuePair<MaterialP0, decimal> entry in materialAbundance)
        {
            if (entry.Key is null)
            {
                throw new ArgumentNullException(nameof(materialAbundance), "Materials cannot be null.");
            }

            if (entry.Value <= 0)
            {
                throw new ArgumentException("Material abundance must be positive.", nameof(materialAbundance));
            }
        }

        Name = name;
        MaterialAbundance = materialAbundance.ToDictionary().AsReadOnly();
    }

    public virtual bool Equals(PlanetType? other)
    {
        if (other is null)
        {
            return false;
        }

        if (EqualityContract != other.EqualityContract)
        {
            return false;
        }

        return Name == other.Name;
    }

    public override int GetHashCode()
    {
        return Name.GetHashCode(StringComparison.Ordinal);
    }
}