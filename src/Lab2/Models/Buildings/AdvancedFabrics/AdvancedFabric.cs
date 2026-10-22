using Itmo.ObjectOrientedProgramming.Lab2.Models.Planets.PlanetTypes;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Recipes.RecipesP1P2;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.AdvancedFabrics;

public record AdvancedFabric : Building, IPrototype<AdvancedFabric>
{
    public RecipeP1P2 Recipe { get; }

    internal AdvancedFabric(decimal cpuUsage, decimal pgUsage, PlanetType planetType, RecipeP1P2 recipe) : base(cpuUsage, pgUsage, planetType)
    {
        ArgumentNullException.ThrowIfNull(recipe);
        Recipe = recipe;
    }

    public override AdvancedFabric Copy()
    {
        return new AdvancedFabric(CpuUsage,  PgUsage, PlanetType, Recipe);
    }
}