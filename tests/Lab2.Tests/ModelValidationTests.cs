using Itmo.ObjectOrientedProgramming.Lab2.Models.Buildings.Factories;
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

public class ModelValidationTests
{
    [Fact(DisplayName = "MaterialP0 с пустым именем")]
    public void MaterialP0EmptyNameThrowsTest()
    {
        Assert.Throws<ArgumentException>(() => new MaterialP0(string.Empty));
        Assert.Throws<ArgumentException>(() => new MaterialP0("   "));
    }

    [Fact(DisplayName = "MaterialP1 с пустым именем")]
    public void MaterialP1EmptyNameThrowsTest()
    {
        Assert.Throws<ArgumentException>(() => new MaterialP1(string.Empty));
    }

    [Fact(DisplayName = "MaterialP2 с пустым именем")]
    public void MaterialP2EmptyNameThrowsTest()
    {
        Assert.Throws<ArgumentException>(() => new MaterialP2(string.Empty));
    }

    [Fact(DisplayName = "MaterialP0Stack с отрицательным количеством")]
    public void MaterialP0StackNegativeQuantityThrowsTest()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new MaterialP0Stack(new MaterialP0("Test"), -1));
    }

    [Fact(DisplayName = "Planet с пустым именем")]
    public void PlanetEmptyNameThrowsTest()
    {
        Assert.Throws<ArgumentException>(() => new Planet(string.Empty, new BarrenPlanetType()));
    }

    [Fact(DisplayName = "Planet с null типом")]
    public void PlanetNullTypeThrowsTest()
    {
        Assert.Throws<ArgumentNullException>(() => new Planet("Test", null!));
    }

    [Fact(DisplayName = "CommandCenter с уровнем вне 0–5")]
    public void CommandCenterInvalidLevelThrowsTest()
    {
        BarrenFactory factory = new(new MoonMiningBuildingParameters());
        Assert.Throws<ArgumentException>(() => factory.CreateCommandCenter(-1));
        Assert.Throws<ArgumentException>(() => factory.CreateCommandCenter(6));
    }

    [Fact(DisplayName = "Extractor с числом workerов вне 1–10")]
    public void ExtractorInvalidWorkersCountThrowsTest()
    {
        BarrenFactory factory = new(new MoonMiningBuildingParameters());
        Assert.Throws<ArgumentException>(() => factory.CreateExtractor(new MaterialP0("Base Metals"), 0));
        Assert.Throws<ArgumentException>(() => factory.CreateExtractor(new MaterialP0("Base Metals"), 11));
    }

    [Fact(DisplayName = "RecipeP0P1 с пустым списком входов")]
    public void RecipeP0P1EmptyInputsThrowsTest()
    {
        Assert.Throws<ArgumentException>(() => new RecipeP0P1(
            Array.Empty<MaterialP0Stack>(),
            new MaterialP1Stack(new MaterialP1("Test"), 10)));
    }

    [Fact(DisplayName = "RecipeP1P2 с дублирующимися входами")]
    public void RecipeP1P2DuplicateInputsThrowsTest()
    {
        Assert.Throws<ArgumentException>(() => new RecipeP1P2(
            new[]
            {
                new MaterialP1Stack(new MaterialP1("A"), 10),
                new MaterialP1Stack(new MaterialP1("A"), 20),
            },
            new MaterialP2Stack(new MaterialP2("Result"), 5)));
    }

    [Fact(DisplayName = "MoonMiningRecipeCatalog возвращает null для несуществующего рецепта")]
    public void CatalogReturnsNullForUnknownRecipeTest()
    {
        MoonMiningRecipeCatalog catalog = new();
        Assert.Null(catalog.GetRecipe(new MaterialP1("Nonexistent")));
        Assert.Null(catalog.GetRecipe(new MaterialP2("Nonexistent")));
    }
}
