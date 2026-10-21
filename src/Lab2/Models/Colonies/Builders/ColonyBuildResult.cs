namespace Itmo.ObjectOrientedProgramming.Lab2.Models.Colonies.Builders;

public abstract record ColonyBuildResult
{
    public record Success(Colony Colony) : ColonyBuildResult;

    public record Failure(string Reason) : ColonyBuildResult;
}