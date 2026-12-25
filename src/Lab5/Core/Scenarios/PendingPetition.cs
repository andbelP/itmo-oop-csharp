namespace Core.Scenarios;

public sealed record PendingPetition(
    Guid Id,
    string AuthorCallSign,
    string Topic);