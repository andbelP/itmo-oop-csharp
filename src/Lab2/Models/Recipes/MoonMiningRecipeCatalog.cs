using Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P0Materials;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P1Materials;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P2Materials;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Recipes.RecipesP0P1;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Recipes.RecipesP1P2;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Recipes;

public sealed class MoonMiningRecipeCatalog : IRecipeCatalog
{
    private readonly Dictionary<MaterialP1, RecipeP0P1> _recipesP0P1 = new()
    {
        [new MaterialP1("Reactive Metals")] = new RecipeP0P1(
            new[] { new MaterialP0Stack(new MaterialP0("Base Metals"), 6000) },
            new MaterialP1Stack(new MaterialP1("Reactive Metals"), 40)),
        [new MaterialP1("Precious Metals")] = new RecipeP0P1(
            new[] { new MaterialP0Stack(new MaterialP0("Noble Metals"), 6000) },
            new MaterialP1Stack(new MaterialP1("Precious Metals"), 40)),
        [new MaterialP1("Bacteria")] = new RecipeP0P1(
            new[] { new MaterialP0Stack(new MaterialP0("Microorganisms"), 6000) },
            new MaterialP1Stack(new MaterialP1("Bacteria"), 40)),
        [new MaterialP1("Industrial Fibers")] = new RecipeP0P1(
            new[] { new MaterialP0Stack(new MaterialP0("Autotrophs"), 6000) },
            new MaterialP1Stack(new MaterialP1("Industrial Fibers"), 40)),
        [new MaterialP1("Proteins")] = new RecipeP0P1(
            new[] { new MaterialP0Stack(new MaterialP0("Complex Organisms"), 6000) },
            new MaterialP1Stack(new MaterialP1("Proteins"), 40)),
        [new MaterialP1("Toxic Metals")] = new RecipeP0P1(
            new[] { new MaterialP0Stack(new MaterialP0("Heavy Metals"), 6000) },
            new MaterialP1Stack(new MaterialP1("Toxic Metals"), 40)),
        [new MaterialP1("Silicon")] = new RecipeP0P1(
            new[] { new MaterialP0Stack(new MaterialP0("Felsic Magma"), 6000) },
            new MaterialP1Stack(new MaterialP1("Silicon"), 40)),
    };

    private readonly Dictionary<MaterialP2, RecipeP1P2> _recipesP1P2 = new()
    {
        [new MaterialP2("Mechanical Parts")] = new RecipeP1P2(
            new[]
            {
                new MaterialP1Stack(new MaterialP1("Precious Metals"), 40),
                new MaterialP1Stack(new MaterialP1("Reactive Metals"), 40),
            },
            new MaterialP2Stack(new MaterialP2("Mechanical Parts"), 5)),
        [new MaterialP2("Nanites")] = new RecipeP1P2(
            new[]
            {
                new MaterialP1Stack(new MaterialP1("Reactive Metals"), 40),
                new MaterialP1Stack(new MaterialP1("Bacteria"), 40),
            },
            new MaterialP2Stack(new MaterialP2("Nanites"), 5)),
        [new MaterialP2("Fertilizer")] = new RecipeP1P2(
            new[]
            {
                new MaterialP1Stack(new MaterialP1("Proteins"), 40),
                new MaterialP1Stack(new MaterialP1("Bacteria"), 40),
            },
            new MaterialP2Stack(new MaterialP2("Fertilizer"), 5)),
        [new MaterialP2("Construction Blocks")] = new RecipeP1P2(
            new[]
            {
                new MaterialP1Stack(new MaterialP1("Toxic Metals"), 40),
                new MaterialP1Stack(new MaterialP1("Reactive Metals"), 40),
            },
            new MaterialP2Stack(new MaterialP2("Construction Blocks"), 5)),
        [new MaterialP2("Microfiber Shielding")] = new RecipeP1P2(
            new[]
            {
                new MaterialP1Stack(new MaterialP1("Silicon"), 40),
                new MaterialP1Stack(new MaterialP1("Industrial Fibers"), 40),
            },
            new MaterialP2Stack(new MaterialP2("Microfiber Shielding"), 5)),
    };

    public RecipeP0P1? GetRecipe(MaterialP1 result)
    {
        if (!_recipesP0P1.ContainsKey(result))
        {
            return null;
        }

        return _recipesP0P1[result];
    }

    public RecipeP1P2? GetRecipe(MaterialP2 result)
    {
        if (!_recipesP1P2.ContainsKey(result))
        {
            return null;
        }

        return _recipesP1P2[result];
    }
}
