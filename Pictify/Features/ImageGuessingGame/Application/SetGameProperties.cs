using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.ImageGuessingGame.Data;
using Pictify.Features.ImageGuessingGame.Domain;
using Pictify.Features.Users.Data;
using Pictify.Features.Users.Domain;

namespace Pictify.Features.ImageGuessingGame.Application;

public class SetGameProperties {
    public record Request(Guid gameId, GameDto gameProperties) : IRequest<Result>;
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
            
            game.State = request.gameProperties.State;
            game.OracleRotate = request.gameProperties.OracleRotate;
            game.NumberOfBots = request.gameProperties.NumberOfBots;
            game.Name = request.gameProperties.Name;
            game.MaxPlayerCount = request.gameProperties.MaxPlayerCount;
            game.NumberOfRoundsToPlay = request.gameProperties.NumberOfRoundsToPlay;

            await _db.SaveChangesAsync();
            
            return Result.Ok();
        }
    }
}
