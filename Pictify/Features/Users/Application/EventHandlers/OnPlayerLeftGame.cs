using MediatR;
using Microsoft.Extensions.Logging;
using Pictify.Features.ImageGuessingGame.Application.Events;
using Pictify.Features.ImageGuessingGame.Data;
using Pictify.Features.Users.Data;

namespace Pictify.Features.Users.Application.EventHandlers;

public class OnPlayerLeftGame : INotificationHandler<PlayerLeftGameEvent>
{
    private readonly UserContext _context;
    private readonly ILogger _logger;

    public OnPlayerLeftGame(UserContext context, ILogger<OnPlayerLeftGame> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task Handle(PlayerLeftGameEvent notification, CancellationToken cancellationToken)
    {
        var user = await _context.Users.FindAsync([notification.UserId], cancellationToken);
        if (user is null)
        {
            _logger.LogWarning("User {UserId} not found when handling PlayerJoinedGameEvent", notification.UserId);
            return;
        }

        user.ActiveGameId = notification.GameId;
        await _context.SaveChangesAsync(cancellationToken);
        
        _logger.LogInformation("User {UserId} joined game {GameId}", notification.UserId, notification.GameId);
    }
}