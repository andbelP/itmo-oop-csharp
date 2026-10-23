using Itmo.ObjectOrientedProgramming.Lab2.Models.Planets.PlanetTypes;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Recipes.RecipesP0P1;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.BaseFactories;

public record BaseFactory : Building, IPrototype<BaseFactory>
{
    public RecipeP0P1 Recipe { get; }

    internal BaseFactory(decimal cpuUsage, decimal pgUsage, PlanetType planetType, RecipeP0P1 recipe) : base(cpuUsage, pgUsage, planetType)
    {
        ArgumentNullException.ThrowIfNull(recipe);
        Recipe = recipe;
    }

    public override BaseFactory Copy()
    {
        return new BaseFactory(CpuUsage,  PgUsage, PlanetType, Recipe);
    }
}