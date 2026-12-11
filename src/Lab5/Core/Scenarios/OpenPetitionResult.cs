using Core.Domain;

namespace Core.Scenarios;

public abstract record OpenPetitionResult
{
    private OpenPetitionResult() { }

    public sealed record Success(Petition Petition) : OpenPetitionResult;

    public sealed record SessionNotOpened : OpenPetitionResult;

    public sealed record EmptyTopic : OpenPetitionResult;
}
