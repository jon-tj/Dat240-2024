using Pictify.SharedKernel;

namespace Pictify.Features.ImageGuessingGame.Application.Events;
public record PlayerScoreChangedEvent(PlayerDto Player, int OldScore) : IDomainEvent;