using Itmo.ObjectOrientedProgramming.Lab2.Models.Planets.PlanetTypes;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Recipes.RecipesP1P2;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.AdvancedFactories;

public record AdvancedFactory : Building, IPrototype<AdvancedFactory>
{
    public RecipeP1P2 Recipe { get; }

    internal AdvancedFactory(decimal cpuUsage, decimal pgUsage, PlanetType planetType, RecipeP1P2 recipe) : base(cpuUsage, pgUsage, planetType)
    {
        ArgumentNullException.ThrowIfNull(recipe);
        Recipe = recipe;
    }

    public override AdvancedFactory Copy()
    {
        return new AdvancedFactory(CpuUsage,  PgUsage, PlanetType, Recipe);
    }
}