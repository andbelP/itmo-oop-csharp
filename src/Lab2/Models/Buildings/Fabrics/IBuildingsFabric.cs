using Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.AdvancedFabrics;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.BaseFabrics;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.CommandCenters;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.Extractors;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P0Materials;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Recipes.RecipesP0P1;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Recipes.RecipesP1P2;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.Fabrics;

public interface IBuildingsFabric
{
    Extractor CreateExtractor(MaterialP0 material, int countOfWorkers);

    CommandCenter CreateCommandCenter(int level);

    BaseFabric CreateBaseFabric(RecipeP0P1 recipe);

    AdvancedFabric CreateAdvancedFabric(RecipeP1P2 recipe);
}