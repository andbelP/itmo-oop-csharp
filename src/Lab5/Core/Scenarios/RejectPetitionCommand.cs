using Mediator;

namespace Core.Scenarios;

public sealed record RejectPetitionCommand(Guid PetitionId) : ICommand<ReviewPetitionResult>;
