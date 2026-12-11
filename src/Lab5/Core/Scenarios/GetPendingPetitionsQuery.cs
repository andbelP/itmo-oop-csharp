using Core.Domain;
using Mediator;

namespace Core.Scenarios;

public sealed record GetPendingPetitionsQuery : IQuery<IReadOnlyList<Petition>>;
