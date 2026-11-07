using Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.AdvancedFactories;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.BaseFactories;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.CommandCenters;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.Extractors;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P0Materials;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Planets.PlanetTypes;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Recipes.RecipesP0P1;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Recipes.RecipesP1P2;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.Factories;

public class TemperateFactory : IBuildingsFactory
{
    private readonly IBuildingsParameters _parameters;

    public TemperateFactory(IBuildingsParameters parameters)
    {
        ArgumentNullException.ThrowIfNull(parameters);
        _parameters = parameters;
    }

    public CommandCenter CreateCommandCenter(int level)
    {
        return new CommandCenter(level, _parameters.GetCommandCenterCpu(level), _parameters.GetCommandCenterPg(level), new TemperatePlanetType());
    }

    public BaseFactory CreateBaseFactory(RecipeP0P1 recipe)
    {
        ArgumentNullException.ThrowIfNull(recipe);
        return new BaseFactory(
            _parameters.GetBaseFactoryCpuUsage(recipe),
            _parameters.GetBaseFactoryPgUsage(recipe),
            new TemperatePlanetType(),
            recipe);
    }

    public AdvancedFactory CreateAdvancedFactory(RecipeP1P2 recipe)
    {
        ArgumentNullException.ThrowIfNull(recipe);
        return new AdvancedFactory(
            _parameters.GetAdvancedFactoryCpuUsage(recipe),
            _parameters.GetAdvancedFactoryPgUsage(recipe),
            new TemperatePlanetType(),
            recipe);
    }

    public Extractor CreateExtractor(MaterialP0 material, int countOfWorkers)
    {
        ArgumentNullException.ThrowIfNull(material);
        return new Extractor(
            _parameters.GetExtractorCpuUsage(material, countOfWorkers),
            _parameters.GetExtractorPgUsage(material, countOfWorkers),
            new TemperatePlanetType(),
            countOfWorkers,
            material);
    }
}