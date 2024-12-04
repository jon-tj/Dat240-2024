using Pictify.Features.Players.Domain;
using Pictify.SharedKernel;

namespace Pictify.Features.Players.Application.Events;
public record PlayerStateChangedEvent(PlayerDto Player, PlayerState OldState) : IDomainEvent;