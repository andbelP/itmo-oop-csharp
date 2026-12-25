using Core.Domain;

namespace Core.Scenarios;

public abstract record LoginResult
{
    private LoginResult() { }

    public sealed record Success(Pilot Pilot) : LoginResult;

    public sealed record InvalidCredentials : LoginResult;
}
