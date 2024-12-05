using MediatR;
using Microsoft.Extensions.Logging;
using Pictify.Features.ImageGuessingGame.Application.Events;
using Pictify.Features.Players.Data;
using Pictify.Features.Players.Domain;

namespace Pictify.Features.Players.Application.EventHandlers;

public class OnNextRoundStarted : INotificationHandler<NextRoundStartedEvent>
{
    private readonly PlayerContext _context;
    private readonly ILogger _logger;

    public OnNextRoundStarted(PlayerContext context, ILogger<OnNextRoundStarted> logger)
    {
        _context = context;
        _logger = logger;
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