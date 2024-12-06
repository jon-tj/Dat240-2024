using Pictify.SharedKernel;

namespace Pictify.Features.ImageGuessingGame.Application.Events;

public record PlayerLeftGameEvent(Guid GameId, Guid PlayerId, Guid? UserId) : IDomainEvent;