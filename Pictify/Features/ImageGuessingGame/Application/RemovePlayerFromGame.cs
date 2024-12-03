using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.ImageGuessingGame.Data;
using Pictify.Features.ImageGuessingGame.Domain;

namespace Pictify.Features.ImageGuessingGame.Application;

public class RemovePlayerFromGame
{
    public record Request(Guid GameId, Guid PlayerId) : IRequest<Result>;
    
    public class Handler(GameContext db) : IRequestHandler<Request, Result>
    {
        private readonly GameContext _db = db ?? throw new ArgumentNullException(nameof(db));

        public async Task<Result> Handle(Request request, CancellationToken cancellationToken)
        {
            var game = await _db.Games
                .FindAsync([request.GameId], cancellationToken);

            if (game is null)
            {
                return Result.Fail($"Could not find game {request.GameId}");
            }

            var result = game.RemovePlayer(request.PlayerId);
            if (result.IsFailed)
                return result;

            if (game.State == Game.GameState.Zombie)
            {
                _db.Games.Remove(game);
            }

            await _db.SaveChangesAsync(cancellationToken);
            return Result.Ok();
        }
    }
}