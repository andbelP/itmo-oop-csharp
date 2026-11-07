using Itmo.ObjectOrientedProgramming.Lab2.Calculations;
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
        IColonyBuilder builder = CreateMechanicalPartsColonyBuilder(2);

        // Act
        ColonyBuildResult result = builder.Build();

        // Assert
        ColonyBuildResult.Success success = Assert.IsType<ColonyBuildResult.Success>(result);
        Colony colony = success.Colony;
        Assert.Equal(2580, colony.TotalCpuUsage);
        Assert.Equal(11900, colony.TotalPgUsage);
        Assert.Equal(12136, colony.CommandCenter.CpuPower);
        Assert.Equal(12000, colony.CommandCenter.PgPower);
    }

    [Fact(DisplayName = "Сценарий 2. Нехватка энергии")]
    public void ColonyBuildWithInsufficientPowerTest()
    {
        // Arrange
        IColonyBuilder builder = CreateMechanicalPartsColonyBuilder(1);

        // Act
        ColonyBuildResult result = builder.Build();

        // Assert
        ColonyBuildResult.Failure failure = Assert.IsType<ColonyBuildResult.Failure>(result);
    }

    [Fact(DisplayName = "Сценарий 3. Здание другого типа планеты")]
    public void ColonyBuildWithDifferentPlanetBuildingTest()
    {
        // Arrange
        LavaFactory lavaFactory = new(new MoonMiningBuildingParameters());
        IColonyBuilder builder = CreateMechanicalPartsColonyBuilder(2, lavaFactory);

        // Act
        ColonyBuildResult result = builder.Build();

        // Assert
        ColonyBuildResult.Failure failure = Assert.IsType<ColonyBuildResult.Failure>(result);
    }

    [Fact(DisplayName = "Сценарий 4. Сырьё не с этой планеты")]
    public void ExtractorWithUnavailableMaterialTest()
    {
        // Arrange
        LavaFactory lavaFactory = new(new MoonMiningBuildingParameters());
        MaterialP0 nobleMetals = new("Noble Metals");

        // Act & Assert
        ArgumentException exception = Assert.Throws<ArgumentException>(() => lavaFactory.CreateExtractor(nobleMetals, 4));
    }

    [Fact(DisplayName = "Сценарий 5. Производство за сутки")]
    public void ColonyProductionForDayTest()
    {
        // Arrange
        Colony colony = Assert.IsType<ColonyBuildResult.Success>(CreateMechanicalPartsColonyBuilder(2).Build()).Colony;
        Calculator calculator = new();

        // Act
        CalculationResult result = calculator.Calculate(colony, 24);

        // Assert
        CalculationResult.Success success = Assert.IsType<CalculationResult.Success>(result);
        Assert.Equal(24, success.HoursSpent);
        MaterialP2Stack mechanicalParts = Assert.Single(success.MaterialsP2);
        Assert.Equal(new MaterialP2("Mechanical Parts"), mechanicalParts.Material);
        Assert.Equal(120, mechanicalParts.Quantity);
        Assert.All(success.MaterialsP0, material => Assert.Equal(0, material.Quantity));
        Assert.All(success.MaterialsP1, material => Assert.Equal(0, material.Quantity));
    }

    [Fact(DisplayName = "Сценарий 6.1. Копирование колонии на планету того же типа")]
    public void ColonyCopyToSamePlanetTypeTest()
    {
        // Arrange
        Colony original = Assert.IsType<ColonyBuildResult.Success>(CreateMechanicalPartsColonyBuilder(2).Build()).Colony;
        Planet targetPlanet = new("Barren-II", new BarrenPlanetType());
        Calculator calculator = new();

        // Act
        ColonyCopyResult result = original.Copy(targetPlanet);

        // Assert
        Colony copy = Assert.IsType<ColonyCopyResult.Success>(result).Colony;
        Assert.NotSame(original, copy);
        Assert.Same(targetPlanet, copy.Planet);
        Assert.Equal("Barren-I", original.Planet.Name);
        Assert.NotSame(original.CommandCenter, copy.CommandCenter);
        Assert.Equal(original.CommandCenter, copy.CommandCenter);
        Assert.NotSame(original.Buildings, copy.Buildings);
        Assert.Equal(original.Buildings.Count, copy.Buildings.Count);
        for (int i = 0; i < original.Buildings.Count; i++)
        {
            Assert.NotSame(original.Buildings[i], copy.Buildings[i]);
            Assert.Equal(original.Buildings[i], copy.Buildings[i]);
        }

        CalculationResult.Success originalProduction = Assert.IsType<CalculationResult.Success>(calculator.Calculate(original, 24));
        CalculationResult.Success copyProduction = Assert.IsType<CalculationResult.Success>(calculator.Calculate(copy, 24));
        Assert.Equal(originalProduction.HoursSpent, copyProduction.HoursSpent);
        Assert.Equal(originalProduction.MaterialsP0, copyProduction.MaterialsP0);
        Assert.Equal(originalProduction.MaterialsP1, copyProduction.MaterialsP1);
        Assert.Equal(originalProduction.MaterialsP2, copyProduction.MaterialsP2);
        MaterialP2Stack mechanicalParts = Assert.Single(copyProduction.MaterialsP2);
        Assert.Equal(new MaterialP2("Mechanical Parts"), mechanicalParts.Material);
        Assert.Equal(120, mechanicalParts.Quantity);
        Assert.All(copyProduction.MaterialsP0, material => Assert.Equal(0, material.Quantity));
        Assert.All(copyProduction.MaterialsP1, material => Assert.Equal(0, material.Quantity));
    }

    [Fact(DisplayName = "Сценарий 6.2. Копирование колонии на планету другого типа")]
    public void ColonyCopyToDifferentPlanetTypeTest()
    {
        // Arrange
        Colony colony = Assert.IsType<ColonyBuildResult.Success>(CreateMechanicalPartsColonyBuilder(2).Build()).Colony;
        Planet targetPlanet = new("Lava-I", new LavaPlanetType());

        // Act
        ColonyCopyResult result = colony.Copy(targetPlanet);

        // Assert
        ColonyCopyResult.Failure failure = Assert.IsType<ColonyCopyResult.Failure>(result);
        Assert.Contains("Planet types", failure.Reason, StringComparison.OrdinalIgnoreCase);
    }

    [Fact(DisplayName = "Сборка колонии на Temperate планете (Fertilizer)")]
    public void TemperateColonyBuildTest()
    {
        // Arrange
        MoonMiningRecipeCatalog catalog = new();
        TemperateFactory factory = new(new MoonMiningBuildingParameters());
        RecipeP0P1 bacteriaRecipe = catalog.GetRecipe(new MaterialP1("Bacteria")) ?? throw new ArgumentException("Recipe not found");
        RecipeP0P1 proteinsRecipe = catalog.GetRecipe(new MaterialP1("Proteins")) ?? throw new ArgumentException("Recipe not found");
        RecipeP1P2 fertilizerRecipe = catalog.GetRecipe(new MaterialP2("Fertilizer")) ?? throw new ArgumentException("Recipe not found");

        IColonyBuilder builder = Colony.CreateBuilder
            .WithPlanet(new Planet("Temperate-I", new TemperatePlanetType()))
            .WithCommandCenter(factory.CreateCommandCenter(3))
            .WithBuilding(factory.CreateExtractor(new MaterialP0("Microorganisms"), 4))
            .WithBuilding(factory.CreateExtractor(new MaterialP0("Complex Organisms"), 4))
            .WithBuilding(factory.CreateBaseFactory(bacteriaRecipe))
            .WithBuilding(factory.CreateBaseFactory(proteinsRecipe))
            .WithBuilding(factory.CreateAdvancedFactory(fertilizerRecipe));

        // Act
        ColonyBuildResult result = builder.Build();

        // Assert
        ColonyBuildResult.Success success = Assert.IsType<ColonyBuildResult.Success>(result);
        Assert.Equal(17215, success.Colony.CommandCenter.CpuPower);
    }

    [Fact(DisplayName = "Сборка колонии на Lava планете")]
    public void LavaColonyBuildTest()
    {
        // Arrange
        MoonMiningRecipeCatalog catalog = new();
        LavaFactory factory = new(new MoonMiningBuildingParameters());
        RecipeP0P1 reactiveMetalsRecipe = catalog.GetRecipe(new MaterialP1("Reactive Metals")) ?? throw new ArgumentException("Recipe not found");
        RecipeP0P1 toxicMetalsRecipe = catalog.GetRecipe(new MaterialP1("Toxic Metals")) ?? throw new ArgumentException("Recipe not found");
        RecipeP1P2 constructionBlocksRecipe = catalog.GetRecipe(new MaterialP2("Construction Blocks")) ?? throw new ArgumentException("Recipe not found");

        IColonyBuilder builder = Colony.CreateBuilder
            .WithPlanet(new Planet("Lava-I", new LavaPlanetType()))
            .WithCommandCenter(factory.CreateCommandCenter(3))
            .WithBuilding(factory.CreateExtractor(new MaterialP0("Base Metals"), 6))
            .WithBuilding(factory.CreateExtractor(new MaterialP0("Heavy Metals"), 4))
            .WithBuilding(factory.CreateBaseFactory(reactiveMetalsRecipe))
            .WithBuilding(factory.CreateBaseFactory(toxicMetalsRecipe))
            .WithBuilding(factory.CreateAdvancedFactory(constructionBlocksRecipe));

        // Act
        ColonyBuildResult result = builder.Build();

        // Assert
        Assert.IsType<ColonyBuildResult.Success>(result);
    }

    [Fact(DisplayName = "Нехватка CPU, уровень 0")]
    public void ColonyBuildWithInsufficientCpuTest()
    {
        // Arrange
        IColonyBuilder builder = CreateMechanicalPartsColonyBuilder(0);

        // Act
        ColonyBuildResult result = builder.Build();

        // Assert
        Assert.IsType<ColonyBuildResult.Failure>(result);
    }

    [Fact(DisplayName = "Только экстракторы")]
    public void ExtractorsOnlyProductionTest()
    {
        // Arrange
        BarrenFactory factory = new(new MoonMiningBuildingParameters());
        IColonyBuilder builder = Colony.CreateBuilder
            .WithPlanet(new Planet("Barren-I", new BarrenPlanetType()))
            .WithCommandCenter(factory.CreateCommandCenter(1))
            .WithBuilding(factory.CreateExtractor(new MaterialP0("Base Metals"), 1));

        Colony colony = Assert.IsType<ColonyBuildResult.Success>(builder.Build()).Colony;
        Calculator calculator = new();

        // Act
        CalculationResult result = calculator.Calculate(colony, 1);

        // Assert
        CalculationResult.Success success = Assert.IsType<CalculationResult.Success>(result);
        MaterialP0Stack baseMetals = success.MaterialsP0.First(m => m.Material == new MaterialP0("Base Metals"));
        Assert.Equal(1500, baseMetals.Quantity);
        Assert.Empty(success.MaterialsP1);
        Assert.Empty(success.MaterialsP2);
    }

    [Fact(DisplayName = "Копирование колонии на Temperate")]
    public void ColonyCopyToTemperatePlanetFailsTest()
    {
        // Arrange
        Colony colony = Assert.IsType<ColonyBuildResult.Success>(CreateMechanicalPartsColonyBuilder(2).Build()).Colony;
        Planet targetPlanet = new("Temperate-I", new TemperatePlanetType());

        // Act
        ColonyCopyResult result = colony.Copy(targetPlanet);

        // Assert
        Assert.IsType<ColonyCopyResult.Failure>(result);
    }

    [Fact(DisplayName = "В колонии только командный центр")]
    public void EmptyColonyBuildTest()
    {
        // Arrange
        BarrenFactory factory = new(new MoonMiningBuildingParameters());
        IColonyBuilder builder = Colony.CreateBuilder
            .WithPlanet(new Planet("Barren-I", new BarrenPlanetType()))
            .WithCommandCenter(factory.CreateCommandCenter(0));

        // Act
        ColonyBuildResult result = builder.Build();

        // Assert
        ColonyBuildResult.Success success = Assert.IsType<ColonyBuildResult.Success>(result);
        Assert.Empty(success.Colony.Buildings);
        Assert.Equal(0, success.Colony.TotalCpuUsage);
        Assert.Equal(0, success.Colony.TotalPgUsage);
    }

    [Fact(DisplayName = "Производство пустой колонии")]
    public void EmptyColonyProductionTest()
    {
        // Arrange
        BarrenFactory factory = new(new MoonMiningBuildingParameters());
        Colony colony = Assert.IsType<ColonyBuildResult.Success>(
            Colony.CreateBuilder
                .WithPlanet(new Planet("Barren-I", new BarrenPlanetType()))
                .WithCommandCenter(factory.CreateCommandCenter(0))
                .Build()).Colony;
        Calculator calculator = new();

        // Act
        CalculationResult result = calculator.Calculate(colony, 10);

        // Assert
        CalculationResult.Success success = Assert.IsType<CalculationResult.Success>(result);
        Assert.Empty(success.MaterialsP0);
        Assert.Empty(success.MaterialsP1);
        Assert.Empty(success.MaterialsP2);
    }

    [Fact(DisplayName = "Кол-во часов отрицательное")]
    public void CalculationWithZeroHoursThrowsTest()
    {
        // Arrange
        BarrenFactory factory = new(new MoonMiningBuildingParameters());
        Colony colony = Assert.IsType<ColonyBuildResult.Success>(
            Colony.CreateBuilder
                .WithPlanet(new Planet("Barren-I", new BarrenPlanetType()))
                .WithCommandCenter(factory.CreateCommandCenter(0))
                .Build()).Colony;
        Calculator calculator = new();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => calculator.Calculate(colony, 0));
        Assert.Throws<ArgumentException>(() => calculator.Calculate(colony, -5));
    }

    [Fact(DisplayName = "Командный центр другого типа планеты")]
    public void CommandCenterWrongPlanetTypeTest()
    {
        // Arrange
        BarrenFactory barrenFactory = new(new MoonMiningBuildingParameters());
        LavaFactory lavaFactory = new(new MoonMiningBuildingParameters());

        IColonyBuilder builder = Colony.CreateBuilder
            .WithPlanet(new Planet("Barren-I", new BarrenPlanetType()))
            .WithCommandCenter(lavaFactory.CreateCommandCenter(3))
            .WithBuilding(barrenFactory.CreateExtractor(new MaterialP0("Base Metals"), 1));

        // Act
        ColonyBuildResult result = builder.Build();

        // Assert
        Assert.IsType<ColonyBuildResult.Failure>(result);
    }

    private IColonyBuilder CreateMechanicalPartsColonyBuilder(int commandCenterLevel)
    {
        return CreateMechanicalPartsColonyBuilder(commandCenterLevel, new BarrenFactory(new MoonMiningBuildingParameters()));
    }

    private IColonyBuilder CreateMechanicalPartsColonyBuilder(int commandCenterLevel, IBuildingsFactory reactiveMetalsFactory)
    {
        MoonMiningRecipeCatalog recipeCatalog = new();
        BarrenFactory barrenFactory = new(new MoonMiningBuildingParameters());
        RecipeP0P1 preciousMetalsRecipe = recipeCatalog.GetRecipe(new MaterialP1("Precious Metals")) ?? throw new ArgumentException("Recipe is not found");
        RecipeP0P1 reactiveMetalsRecipe = recipeCatalog.GetRecipe(new MaterialP1("Reactive Metals")) ?? throw new ArgumentException("Recipe is not found");
        RecipeP1P2 mechanicalPartsRecipe = recipeCatalog.GetRecipe(new MaterialP2("Mechanical Parts")) ?? throw new ArgumentException("Recipe is not found");

        return Colony.CreateBuilder.WithPlanet(new Planet("Barren-I", new BarrenPlanetType()))
            .WithCommandCenter(barrenFactory.CreateCommandCenter(commandCenterLevel))
            .WithBuilding(barrenFactory.CreateExtractor(new MaterialP0("Noble Metals"), 4))
            .WithBuilding(barrenFactory.CreateExtractor(new MaterialP0("Base Metals"), 4))
            .WithBuilding(barrenFactory.CreateBaseFactory(preciousMetalsRecipe))
            .WithBuilding(reactiveMetalsFactory.CreateBaseFactory(reactiveMetalsRecipe))
            .WithBuilding(barrenFactory.CreateAdvancedFactory(mechanicalPartsRecipe));
    }
}