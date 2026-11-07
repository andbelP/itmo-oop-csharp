using Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P0Materials;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P1Materials;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Recipes.RecipesP0P1;

public record RecipeP0P1
{
    public IReadOnlyList<MaterialP0Stack> From { get; }

    public MaterialP1Stack To { get; }

    public RecipeP0P1(IReadOnlyList<MaterialP0Stack> from, MaterialP1Stack to)
    {
        ArgumentNullException.ThrowIfNull(from);
        ArgumentNullException.ThrowIfNull(to);

        if (from.Count == 0)
        {
            throw new ArgumentException("Recipe must have at least one input.", nameof(from));
        }

        var materials = new HashSet<MaterialP0>();
        foreach (MaterialP0Stack input in from)
        {
            if (input is null)
            {
                throw new ArgumentNullException(nameof(from), "Recipe inputs cannot contain null.");
            }

            if (input.Quantity <= 0)
            {
                throw new ArgumentException("Recipe input quantities must be positive.", nameof(from));
            }

            if (!materials.Add(input.Material))
            {
                throw new ArgumentException("Recipe inputs must contain distinct materials.", nameof(from));
            }
        }

        if (to.Quantity <= 0)
        {
            throw new ArgumentException("Recipe output quantity must be positive.", nameof(to));
        }

        From = from.ToList().AsReadOnly();
        To = to;
    }
}
