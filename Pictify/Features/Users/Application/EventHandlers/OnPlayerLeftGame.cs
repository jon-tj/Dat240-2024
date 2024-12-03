using MediatR;
using Microsoft.Extensions.Logging;
using Pictify.Features.ImageGuessingGame.Application.Events;
using Pictify.Features.Users.Data;

namespace Pictify.Features.Users.Application.EventHandlers;

public class OnPlayerLeftGame : INotificationHandler<PlayerLeftGameEvent>
{
    private readonly UserContext _userContext;
    private readonly ILogger _logger;

    public OnPlayerLeftGame(UserContext userContext, ILogger<OnPlayerLeftGame> logger)
    {
        _userContext = userContext;
        _logger = logger;
    }

    public async Task Handle(PlayerLeftGameEvent notification, CancellationToken cancellationToken)
    {
        var user = await _userContext.Users.FindAsync([notification.PlayerId], cancellationToken);
        if (user is null)
        {
            _logger.LogWarning("User {UserId} not found when handling PlayerJoinedGameEvent", notification.PlayerId);
            return;
        }

        user.ActiveGameId = notification.GameId;
        await _userContext.SaveChangesAsync(cancellationToken);
        
        _logger.LogInformation("User {UserId} joined game {GameId}", notification.PlayerId, notification.GameId);
    }
}