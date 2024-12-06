using MediatR;
using Microsoft.Extensions.Logging;
using Pictify.Features.ImageGuessingGame.Application.Events;
using Pictify.Features.Players.Data;

namespace Pictify.Features.Players.Application.EventHandlers;

/// <summary>
/// Handles the event of when a player has left the game.
/// </summary>
public class OnPlayerLeftGame : INotificationHandler<PlayerLeftGameEvent>
{
    private readonly PlayerContext _db;
    private readonly ILogger _logger;

    public OnPlayerLeftGame(PlayerContext context, ILogger<OnPlayerLeftGame> logger)
    {
        _db = context;
        _logger = logger;
    }

    public async Task Handle(PlayerLeftGameEvent notification, CancellationToken cancellationToken)
    {
        var player = await _db.Players.FindAsync([notification.PlayerId], cancellationToken);
        if (player is null)
        {
            _logger.LogWarning("Player {PlayerId} not found when handling PlayerLeftGameEvent", notification.PlayerId);
            return;
        }
        
        _logger.LogDebug("Player {PlayerId} left game {GameId}", notification.PlayerId, notification.GameId);
        _db.Players.Remove(player);
        await _db.SaveChangesAsync(cancellationToken);
    }
}