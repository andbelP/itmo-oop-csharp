namespace Core.Scenarios;

public abstract record ReviewPetitionResult
{
    private ReviewPetitionResult() { }

    public sealed record Success : ReviewPetitionResult;

    public sealed record SessionNotOpened : ReviewPetitionResult;

    public sealed record NotFound : ReviewPetitionResult;

    public sealed record AlreadyReviewed : ReviewPetitionResult;

    public sealed record OwnPetition : ReviewPetitionResult;
}
