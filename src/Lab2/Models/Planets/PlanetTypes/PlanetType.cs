using Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P0Materials;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Planets.PlanetTypes;

public abstract record PlanetType(string Name, IReadOnlyDictionary<MaterialP0, decimal> MaterialAbundance)
{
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