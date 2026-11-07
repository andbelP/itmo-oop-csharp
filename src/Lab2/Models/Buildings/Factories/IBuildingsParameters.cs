using Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P0Materials;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Recipes.RecipesP0P1;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Recipes.RecipesP1P2;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.Factories;

public interface IBuildingsParameters
{
    int GetCommandCenterCpu(int level);

    int GetCommandCenterPg(int level);

    int GetExtractorCpuUsage(MaterialP0 material, int workersCount);

    int GetExtractorPgUsage(MaterialP0 material, int workersCount);

    int GetBaseFactoryCpuUsage(RecipeP0P1 recipe);

    int GetBaseFactoryPgUsage(RecipeP0P1 recipe);

    int GetAdvancedFactoryCpuUsage(RecipeP1P2 recipe);

    int GetAdvancedFactoryPgUsage(RecipeP1P2 recipeP0P1);
}