using FluentResults;
using MediatR;
using Pictify.Features.ImageGuessingGame.Data;
using Pictify.Features.ImageGuessingGame.Domain;

namespace Pictify.Features.ImageGuessingGame.Application;

/// <summary>
/// Removes a player from the game. If the game has no human players left, the game is removed from the database.
/// </summary>
public class RemovePlayerFromGame
{
    public record Request(Guid GameId, Guid PlayerId) : IRequest<Result>;
    
    public class Handler(GameContext db) : IRequestHandler<Request, Result>
    {
        private readonly GameContext _db = db ?? throw new ArgumentNullException(nameof(db));

        public async Task<Result> Handle(Request request, CancellationToken cancellationToken)
        {
            if (_db.Games == null)
                return Result.Fail("Games collection is null");

            var game = await _db.Games
                .FindAsync([request.GameId], cancellationToken);

            if (game is null)
                return Result.Fail($"Could not find game {request.GameId}");

            var result = game.RemovePlayer(request.PlayerId);
            if (result.IsFailed)
                return result;

            // Game enters zombie state if no players are in the game.
            // For now we can just remove the game from the database, in the future
            // it may be interesting to look at how such games behave.
            if (game.State == Game.GameState.Zombie)
                _db.Games.Remove(game);

            await _db.SaveChangesAsync(cancellationToken);
            return Result.Ok();
        }
    }
}