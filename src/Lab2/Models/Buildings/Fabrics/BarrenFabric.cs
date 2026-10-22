using Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.AdvancedFabrics;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.BaseFabrics;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.CommandCenters;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.Extractors;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P0Materials;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Planets.PlanetTypes;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Recipes.RecipesP0P1;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Recipes.RecipesP1P2;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.Fabrics;

public class BarrenFabric : IBuildingsFabric
{
    private readonly IBuildingsParameters _parameters;

    public BarrenFabric(IBuildingsParameters parameters)
    {
        ArgumentNullException.ThrowIfNull(parameters);
        _parameters = parameters;
    }

    public CommandCenter CreateCommandCenter(int level)
    {
        return new CommandCenter(level, _parameters.GetCommandCenterCpu(level), _parameters.GetCommandCenterPg(level), new BarrenPlanetType());
    }

    public BaseFabric CreateBaseFabric(RecipeP0P1 recipe)
    {
        ArgumentNullException.ThrowIfNull(recipe);
        return new BaseFabric(
            _parameters.GetBaseFabricCpuUsage(recipe),
            _parameters.GetBaseFabricPgUsage(recipe),
            new BarrenPlanetType(),
            recipe);
    }

    public AdvancedFabric CreateAdvancedFabric(RecipeP1P2 recipe)
    {
        ArgumentNullException.ThrowIfNull(recipe);
        return new AdvancedFabric(
            _parameters.GetAdvancedFabricCpuUsage(recipe),
            _parameters.GetAdvancedFabricPgUsage(recipe),
            new BarrenPlanetType(),
            recipe);
    }

    public Extractor CreateExtractor(MaterialP0 material, int countOfWorkers)
    {
        ArgumentNullException.ThrowIfNull(material);
        return new Extractor(
            _parameters.GetExtractorCpuUsage(material, countOfWorkers),
            _parameters.GetExtractorPgUsage(material, countOfWorkers),
            new BarrenPlanetType(),
            countOfWorkers,
            material);
    }
}