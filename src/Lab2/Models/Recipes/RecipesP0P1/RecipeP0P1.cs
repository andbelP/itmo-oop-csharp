using Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P0Materials;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P1Materials;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Recipes.RecipesP0P1;

public record RecipeP0P1(IReadOnlyList<MaterialP0Stack> From, MaterialP1Stack To);