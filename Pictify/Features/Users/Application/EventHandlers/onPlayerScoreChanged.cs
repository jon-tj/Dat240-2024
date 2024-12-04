using MediatR;
using Microsoft.Extensions.Logging;
using Pictify.Features.ImageGuessingGame.Application.Events;
using Pictify.Features.Players.Application.Events;
using Pictify.Features.Users.Data;

namespace Pictify.Features.Users.Application.EventHandlers;

public class onPlayerScoreChanged : INotificationHandler<PlayerScoreChangedEvent>
{
    private readonly UserContext _context;
    private readonly ILogger _logger;

    public onPlayerScoreChanged(UserContext context, ILogger<OnPlayerLeftGame> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task Handle(PlayerScoreChangedEvent notification, CancellationToken cancellationToken)
    {
        var user = await _context.Users.FindAsync([notification.Player.UserId], cancellationToken);
        if (user is null)
        {
            _logger.LogWarning("User {UserId} not found when handling PlayerJoinedGameEvent", notification.Player.UserId);
            return;
        }

        user.Score += notification.Player.Score - notification.OldScore;
        await _context.SaveChangesAsync(cancellationToken);
    }
}