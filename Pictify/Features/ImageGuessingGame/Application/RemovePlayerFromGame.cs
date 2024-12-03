using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.ImageGuessingGame.Data;
using Pictify.Features.ImageGuessingGame.Domain;

namespace Pictify.Features.ImageGuessingGame.Application;

public class RemovePlayerFromGame {
    public record Request(Guid gameId, Guid playerId) : IRequest<Result>;
    public class Handler(GameContext db) : IRequestHandler<Request, Result> {
        private readonly GameContext _db = db ?? throw new ArgumentNullException(nameof(db));
        public async Task<Result> Handle(Request request, CancellationToken cancellationToken)
        {
            Game? game = await _db.Games
                .Where(o => o.Id == request.gameId)
                .SingleOrDefaultAsync(cancellationToken);

            if(game is null){
                return Result.Fail($"Could not find game {request.gameId}");
            }
            if(game.PlayerIds.Contains(request.playerId)){
                game.PlayerIds.Remove(request.playerId);
                if(game.PlayerIds.Count==0)
                    _db.Games.Remove(game);
                await _db.SaveChangesAsync();
                return Result.Ok();
            }else{
                return Result.Fail($"Player not found in game: playerId '{request.playerId}'");
            }
        }
    }
}
