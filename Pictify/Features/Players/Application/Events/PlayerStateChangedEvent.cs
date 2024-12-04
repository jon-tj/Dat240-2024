using Pictify.Features.Players.Domain;
using Pictify.SharedKernel;

namespace Pictify.Features.Players.Application.Events;
public record PlayerStateChangedEvent(Guid PlayerId, PlayerState OldState, PlayerState NewState) : IDomainEvent;