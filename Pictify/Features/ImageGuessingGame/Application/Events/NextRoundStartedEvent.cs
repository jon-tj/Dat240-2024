using Pictify.SharedKernel;

namespace Pictify.Features.ImageGuessingGame.Application.Events;

public record NextRoundStartedEvent(Guid GameId, int CurrentRoundNumber) : IDomainEvent;