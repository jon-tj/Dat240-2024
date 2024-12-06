using MediatR;
using Microsoft.Extensions.Logging;
using Pictify.Features.ImageGuessingGame.Application.Events;
using Pictify.Features.Players.Data;
using Pictify.Features.Players.Domain;

namespace Pictify.Features.Players.Application.EventHandlers;

/// <summary>
/// Handles the event of when the next round has started.
/// </summary>
public class OnNextRoundStarted : INotificationHandler<NextRoundStartedEvent>
{
    private readonly PlayerContext _context;

    public OnNextRoundStarted(PlayerContext context, ILogger<OnNextRoundStarted> logger)
    {
        _context = context;
    }

    public async Task Handle(NextRoundStartedEvent notification, CancellationToken cancellationToken)
    {
        var players = _context.Players.Where(p=>p.GameId==notification.GameId);
        foreach(var player in players){
            player.GuessesLeft = BasePlayer.NumberGuessesPerRound;
        }

        await _context.SaveChangesAsync(cancellationToken);
    }
}