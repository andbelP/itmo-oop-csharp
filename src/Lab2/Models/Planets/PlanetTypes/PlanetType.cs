using Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P0Materials;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Planets.PlanetTypes;

public abstract record PlanetType
{
    public string Name { get; }

    public IReadOnlyDictionary<MaterialP0, decimal> MaterialAbundance { get; }

    protected PlanetType(string name, IReadOnlyDictionary<MaterialP0, decimal> materialAbundance)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        MaterialAbundance = materialAbundance ?? throw new ArgumentNullException(nameof(materialAbundance));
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