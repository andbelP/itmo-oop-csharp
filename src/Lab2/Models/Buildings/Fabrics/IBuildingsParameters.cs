using Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P0Materials;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Recipes.RecipesP0P1;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Recipes.RecipesP1P2;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.Fabrics;

public interface IBuildingsParameters
{
    decimal GetCommandCenterCpu(int level);

    decimal GetCommandCenterPg(int level);

    decimal GetExtractorCpuUsage(MaterialP0 material, int workersCount);

    decimal GetExtractorPgUsage(MaterialP0 material, int workersCount);

    decimal GetBaseFabricCpuUsage(RecipeP0P1 recipe);

    decimal GetBaseFabricPgUsage(RecipeP0P1 recipe);

    decimal GetAdvancedFabricCpuUsage(RecipeP1P2 recipe);

    decimal GetAdvancedFabricPgUsage(RecipeP1P2 recipeP0P1);
}