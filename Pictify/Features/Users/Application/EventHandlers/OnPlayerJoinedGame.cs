using MediatR;
using Microsoft.Extensions.Logging;
using Pictify.Features.ImageGuessingGame.Application.Events;
using Pictify.Features.Users.Data;

namespace Pictify.Features.Users.Application.EventHandlers;

public class OnPlayerJoinedGame : INotificationHandler<PlayerJoinedGameEvent>
{
    private readonly UserContext _userContext;
    private readonly ILogger _logger;

    public OnPlayerJoinedGame(UserContext userContext, ILogger<OnPlayerJoinedGame> logger)
    {
        _userContext = userContext;
        _logger = logger;
    }

    public async Task Handle(PlayerJoinedGameEvent notification, CancellationToken cancellationToken)
    {
        var user = await _userContext.Users.FindAsync([notification.Player.UserId], cancellationToken);
        
        if (user is null)
        {
            _logger.LogWarning("User {UserId} not found when handling PlayerJoinedGameEvent", notification.Player.UserId);
            return;
        }

        user.ActiveGameId = notification.GameId;
        await _userContext.SaveChangesAsync(cancellationToken);
        
        _logger.LogInformation("User {UserId} joined game {GameId}", notification.Player.UserId, notification.GameId);
    }
}