using Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.Factories;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Colonies;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P0Materials;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P1Materials;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P2Materials;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Planets;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Planets.PlanetTypes;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Recipes;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Recipes.RecipesP0P1;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Recipes.RecipesP1P2;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests;

public class ScenarioTests
{
    [Fact(DisplayName = "Сценарий 1. Сборка колонии")]
    public void ColonyBuildTest()
    {
        // Arrange
        MoonMiningRecipeCatalog recipeCatalog = new();
        BarrenFactory barrenFactory = new(new MoonMiningBuildingParameters());
        RecipeP0P1 preciousMetalsRecipe = recipeCatalog.GetRecipe(new MaterialP1("Precious Metals")) ?? throw new ArgumentException("Recipe is not found");
        RecipeP0P1 reactiveMetalsRecipe = recipeCatalog.GetRecipe(new MaterialP1("Reactive Metals")) ?? throw new ArgumentException("Recipe is not found");
        RecipeP1P2 mechanicalPartsRecipe = recipeCatalog.GetRecipe(new MaterialP2("Mechanical Parts")) ?? throw new ArgumentException("Recipe is not found");

        // Act
        ColonyBuildResult colonyBuildResult = Colony.CreateBuilder.WithPlanet(new Planet("Barren-I", new BarrenPlanetType()))
            .WithCommandCenter(barrenFactory.CreateCommandCenter(2))
            .WithBuilding(barrenFactory.CreateExtractor(new MaterialP0("Noble Metals"), 4))
            .WithBuilding(barrenFactory.CreateExtractor(new MaterialP0("Base Metals"), 4))
            .WithBuilding(barrenFactory.CreateBaseFactory(preciousMetalsRecipe))
            .WithBuilding(barrenFactory.CreateBaseFactory(reactiveMetalsRecipe))
            .WithBuilding(barrenFactory.CreateAdvancedFactory(mechanicalPartsRecipe))
            .Build();

        // Assert
        ColonyBuildResult.Success success = Assert.IsType<ColonyBuildResult.Success>(colonyBuildResult);
        Colony colony = success.Colony;
        Assert.Equal(2580, colony.TotalCpuUsage);
        Assert.Equal(11900, colony.TotalPgUsage);

        Assert.Equal(12136, colony.CommandCenter.CpuPower);
        Assert.Equal(12000, colony.CommandCenter.PgPower);
    }
}