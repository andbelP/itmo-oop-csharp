using Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.AdvancedFactories;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.BaseFactories;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.CommandCenters;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.Extractors;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P0Materials;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Recipes.RecipesP0P1;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Recipes.RecipesP1P2;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.Factories;

public interface IBuildingsFactory
{
    Extractor CreateExtractor(MaterialP0 material, int countOfWorkers);

    CommandCenter CreateCommandCenter(int level);

    BaseFactory CreateBaseFactory(RecipeP0P1 recipe);

    AdvancedFactory CreateAdvancedFactory(RecipeP1P2 recipe);
}