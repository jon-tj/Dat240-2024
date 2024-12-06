using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.ImageGuessingGame.Data;

namespace Pictify.Features.ImageGuessingGame.Application;

/// <summary>
/// Elects a new oracle for the game with the specified election mode (MustBeBot or AnyPlayer).
/// </summary>
public class ElectNewOracle {
    public record Request(Guid GameId, OracleElectionMode ElectionMode) : IRequest<Result<Guid>>;
    public class Handler(GameContext db) : IRequestHandler<Request, Result<Guid>> {
        private readonly GameContext _db = db ?? throw new ArgumentNullException(nameof(db));
        public async Task<Result<Guid>> Handle(Request request, CancellationToken cancellationToken)
        {
            var game = await _db.Games
                .SingleOrDefaultAsync(g => g.Id == request.GameId, cancellationToken);
            if(game is null){
                return Result.Fail("No game found!");
            }
            game.ElectNewOracle(request.ElectionMode);
            return Result.Ok(game.OraclePlayerId);
        }
    }
}
