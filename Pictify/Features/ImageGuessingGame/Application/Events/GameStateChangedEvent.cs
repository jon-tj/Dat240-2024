using Pictify.SharedKernel;
using static Pictify.Features.ImageGuessingGame.Domain.Game;

namespace Pictify.Features.ImageGuessingGame.Application.Events;
public record GameStateChangedEvent(Guid GameId, GameState OldState, GameState NewState) : IDomainEvent;