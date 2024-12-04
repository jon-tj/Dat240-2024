using Pictify.SharedKernel;

namespace Pictify.Features.Players.Application.Events;
public record PlayerScoreChangedEvent(PlayerDto Player, int OldScore) : IDomainEvent;