using Mediator;

namespace Core.Scenarios;

public sealed record AcceptPetitionCommand(Guid PetitionId) : ICommand<ReviewPetitionResult>;
