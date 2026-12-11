using Mediator;

namespace Core.Scenarios;

public sealed record GetPendingPetitionsQuery : IQuery<IReadOnlyList<PendingPetition>>;
