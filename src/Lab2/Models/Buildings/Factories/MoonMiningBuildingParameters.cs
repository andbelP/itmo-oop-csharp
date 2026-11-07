using Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P0Materials;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Recipes.RecipesP0P1;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Recipes.RecipesP1P2;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.Factories;

public class MoonMiningBuildingParameters : IBuildingsParameters
{
    public int GetAdvancedFactoryCpuUsage(RecipeP1P2 recipe)
    {
        return 500;
    }

    public int GetBaseFactoryCpuUsage(RecipeP0P1 recipe)
    {
        return 200;
    }

    public int GetAdvancedFactoryPgUsage(RecipeP1P2 recipeP0P1)
    {
        return 700;
    }

    public int GetBaseFactoryPgUsage(RecipeP0P1 recipe)
    {
        return 800;
    }

    public int GetCommandCenterCpu(int level)
    {
        switch (level)
        {
            case 0:
            {
                return 1675;
            }

            case 1:
            {
                return 7057;
            }

            case 2:
            {
                return 12136;
            }

            case 3:
            {
                return 17215;
            }

            case 4:
            {
                return 21315;
            }

            case 5:
            {
                return 25415;
            }
        }

        throw new ArgumentException("Invalid Command Center level", nameof(level));
    }

    public int GetCommandCenterPg(int level)
    {
        switch (level)
        {
            case 0:
            {
                return 6000;
            }

            case 1:
            {
                return 9000;
            }

            case 2:
            {
                return 12000;
            }

            case 3:
            {
                return 15000;
            }

            case 4:
            {
                return 17000;
            }

            case 5:
            {
                return 19000;
            }
        }

        throw new ArgumentException("Invalid Command Center level", nameof(level));
    }

    public int GetExtractorCpuUsage(MaterialP0 material, int workersCount)
    {
        ArgumentNullException.ThrowIfNull(material);
        if (workersCount < 1 || workersCount > 10)
        {
            throw new ArgumentException("workersCount must be between 1 and 10.", nameof(workersCount));
        }

        return 400 + (110 * workersCount);
    }

    public int GetExtractorPgUsage(MaterialP0 material, int workersCount)
    {
        ArgumentNullException.ThrowIfNull(material);
        if (workersCount < 1 || workersCount > 10)
        {
            throw new ArgumentException("workersCount must be between 1 and 10.", nameof(workersCount));
        }

        return 2600 + (550 * workersCount);
    }
}
