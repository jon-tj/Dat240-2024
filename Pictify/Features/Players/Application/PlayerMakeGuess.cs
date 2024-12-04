using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.Players.Application;
using Pictify.Features.Players.Data;

namespace Pictify.Features.ImageGuessingGame.Application;

public class PlayerMakeGuess {
    public record Request(Guid playerId, bool guessWasCorrect) : IRequest<Result<int>>;
    public class Handler(PlayerContext db) : IRequestHandler<Request, Result<int>> {
        private readonly PlayerContext _db = db ?? throw new ArgumentNullException(nameof(db));
        public async Task<Result<int>> Handle(Request request, CancellationToken cancellationToken)
        {
            var pl = await _db.Players.Where(p => p.Id == request.playerId).FirstOrDefaultAsync();

            if(pl is null)
                return Result.Fail("Player not found");
            
            if(request.guessWasCorrect){
                pl.Score++;
                pl.GuessesLeft = 0;
            }else{
                pl.GuessesLeft--;
            }

            await _db.SaveChangesAsync();

            return Result.Ok(pl.Score);
        }
    }
}
