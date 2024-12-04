using Pictify.Features.Players.Application;
using Pictify.SharedKernel;

namespace Pictify.Features.ImageGuessingGame.Application.Events;

public record PlayerJoinedGameEvent(Guid GameId, PlayerDto Player) : IDomainEvent;
