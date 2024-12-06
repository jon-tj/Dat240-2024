using Pictify.Features.ImageGuessingGame.Domain;
using Pictify.SharedKernel;

namespace Pictify.Features.ImageGuessingGame.Application.Events;
public record PlayerStateChangedEvent(PlayerDto Player, PlayerState OldState) : IDomainEvent;