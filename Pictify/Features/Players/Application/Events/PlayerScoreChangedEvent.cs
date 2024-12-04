using Pictify.SharedKernel;

namespace Pictify.Features.Players.Application.Events;
public record PlayerScoreChangedEvent(Guid PlayerId, int OldScore, int NewScore) : IDomainEvent;