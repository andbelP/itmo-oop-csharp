namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Colonies;

public abstract record ColonyCopyResult
{
    public record Success(Colony Colony) : ColonyCopyResult;

    public record Failure(string Reason) : ColonyCopyResult;
}