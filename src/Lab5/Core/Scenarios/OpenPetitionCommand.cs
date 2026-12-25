using Mediator;

namespace Core.Scenarios;

public sealed record OpenPetitionCommand(string Topic) : ICommand<OpenPetitionResult>;
