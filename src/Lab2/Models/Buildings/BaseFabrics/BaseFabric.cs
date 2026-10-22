using Itmo.ObjectOrientedProgramming.Lab2.Models.Planets.PlanetTypes;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Recipes.RecipesP0P1;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.BaseFabrics;

public record BaseFabric : Building, IPrototype<BaseFabric>
{
    public RecipeP0P1 Recipe { get; }

    internal BaseFabric(decimal cpuUsage, decimal pgUsage, PlanetType planetType, RecipeP0P1 recipe) : base(cpuUsage, pgUsage, planetType)
    {
        ArgumentNullException.ThrowIfNull(recipe);
        Recipe = recipe;
    }

    public override BaseFabric Copy()
    {
        return new BaseFabric(CpuUsage,  PgUsage, PlanetType, Recipe);
    }
}