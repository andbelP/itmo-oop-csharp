using Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P0Materials;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P1Materials;
using Itmo.ObjectOrientedProgramming.Lab2.Models.Materials.P2Materials;

namespace Itmo.ObjectOrientedProgramming.Lab2.Calculations;

public abstract record CalculationResult
{
    public record Success(int HoursSpent, IReadOnlyCollection<MaterialP0Stack> MaterialsP0, IReadOnlyCollection<MaterialP1Stack> MaterialsP1, IReadOnlyCollection<MaterialP2Stack> MaterialsP2) : CalculationResult;

    public record Failure(string Reason) : CalculationResult;
}