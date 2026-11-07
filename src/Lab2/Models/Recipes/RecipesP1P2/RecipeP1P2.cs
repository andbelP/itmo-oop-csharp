using Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P1Materials;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P2Materials;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Recipes.RecipesP1P2;

public record RecipeP1P2
{
    public IReadOnlyList<MaterialP1Stack> From { get; }

    public MaterialP2Stack To { get; }

    public RecipeP1P2(IReadOnlyList<MaterialP1Stack> from, MaterialP2Stack to)
    {
        ArgumentNullException.ThrowIfNull(from);
        ArgumentNullException.ThrowIfNull(to);

        if (from.Count == 0)
        {
            throw new ArgumentException("Recipe must have at least one input.", nameof(from));
        }

        var materials = new HashSet<MaterialP1>();
        foreach (MaterialP1Stack input in from)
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
