using Pictify.SharedKernel;

namespace Pictify.Features.ImageGuessingGame.Application.Events;

public record PlayerJoinedGameEvent(Guid GameId, Guid PlayerId) : IDomainEvent;
