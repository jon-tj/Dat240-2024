using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.ImageGuessingGame.Data;

namespace Pictify.Features.ImageGuessingGame.Application;

public class PlayerMakeGuess {
    public record Request(Guid PlayerId, bool GuessWasCorrect) : IRequest<Result<int>>;
    public class Handler(GameContext db) : IRequestHandler<Request, Result<int>> {
        private readonly GameContext _db = db ?? throw new ArgumentNullException(nameof(db));
        public async Task<Result<int>> Handle(Request request, CancellationToken cancellationToken)
        {
            if (_db.Players == null)
                return Result.Fail("Players collection is null");

            var pl = await _db.Players.Where(p => p.Id == request.PlayerId).FirstOrDefaultAsync();

            if(pl is null)
                return Result.Fail("Player not found");
            
            if(request.GuessWasCorrect){
                pl.Score++;
                pl.GuessesLeft = 0;
            }else{
                pl.GuessesLeft--;
            }

            await _db.SaveChangesAsync();

            return Result.Ok(pl.GuessesLeft);
        }
    }
}
