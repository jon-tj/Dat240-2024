using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Pictify.Features.ImageGuessingGame.Data;
using Pictify.Features.ImageGuessingGame.Domain;
using Pictify.Features.Users.Application;
using Pictify.Features.Users.Data;
using Pictify.Features.Users.Domain;

namespace Pictify.Features.ImageGuessingGame.Application;

public class AddPlayerToGame {
    public record Request(Guid gameId, Guid playerId) : IRequest<Result>;
    public class Handler(GameContext db, UserContext users) : IRequestHandler<Request, Result> {
        private readonly GameContext _db = db ?? throw new ArgumentNullException(nameof(db));
        private readonly UserContext _users = users ?? throw new ArgumentNullException(nameof(users));
        public async Task<Result> Handle(Request request, CancellationToken cancellationToken)
        {
            
            User? user = await _users.Users
                .Where(o => o.Id == request.playerId)
                .SingleOrDefaultAsync(cancellationToken);

            if(user is null){
                return Result.Fail($"Could not find user {request.playerId}");
            }

            // If the user is already in another game, remove them from the previous game.
            if(user.ActiveGameId!=Guid.Empty && user.ActiveGameId != request.gameId){
                var oldGame = await _db.Games
                    .Where(o => o.Id == user.ActiveGameId)
                    .SingleOrDefaultAsync(cancellationToken);

                if(oldGame is not null){
                    oldGame.PlayerIds.Remove(request.playerId);
                    if(oldGame.PlayerIds.Count==0)
                        _db.Games.Remove(oldGame);
                }
                user.ActiveGameId = Guid.Empty;
            }

            Game? game = await _db.Games
                .Where(o => o.Id == request.gameId)
                .SingleOrDefaultAsync(cancellationToken);

            if(game is null){
                return Result.Fail($"Could not find game {request.gameId}");
            }
            
            user.ActiveGameId = game.Id;

            // Add the user to the game database (duplication of data is good here!)
            if(!game.PlayerIds.Contains(request.playerId)){
                game.PlayerIds.Add(request.playerId);
                await _db.SaveChangesAsync();
            }

            await _users.SaveChangesAsync();
            
            Console.WriteLine($"User {request.playerId} added to game {game.Id}");
            
            return Result.Ok();
        }
    }
}
