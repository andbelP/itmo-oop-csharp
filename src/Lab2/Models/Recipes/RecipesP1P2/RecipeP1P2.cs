using Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P1Materials;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P2Materials;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Recipes.RecipesP1P2;

public record RecipeP1P2(IReadOnlyList<MaterialP1Stack> From, MaterialP2Stack To);