using Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Contracts;

public abstract record ContractResult
{
    private ContractResult() { }

    public record Completed(
        int FlightCount,
        decimal SpentTime,
        decimal ExtractedVolume,
        IReadOnlyList<MineralStack> EarnedMinerals,
        int RemainingOreUnits,
        decimal Revenue,
        decimal RentPrice,
        decimal Fee,
        decimal Profit) : ContractResult;

    public record Rejected(string Reason) : ContractResult;
}