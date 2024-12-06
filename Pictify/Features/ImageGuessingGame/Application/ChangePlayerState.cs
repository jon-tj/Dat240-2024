using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.ImageGuessingGame.Data;
using Pictify.Features.ImageGuessingGame.Application;

namespace Pictify.Features.Players.Application;

public class ChangePlayerState {
    public record Request(Guid PlayerId, PlayerState State) : IRequest<Result>;
    public class Handler(GameContext db) : IRequestHandler<Request, Result> {
        private readonly GameContext _db = db ?? throw new ArgumentNullException(nameof(db));
        public async Task<Result> Handle(Request request, CancellationToken cancellationToken)
        {
            if (_db.Players == null)
                return Result.Fail("Players collection is null");

            var pl = await _db.Players.Where(p => p.Id == request.PlayerId).FirstOrDefaultAsync();

            if (pl is null)
                return Result.Fail("Player not found");

            pl.State = request.State; // Assign the parsed enum value to the player's state

            await _db.SaveChangesAsync(cancellationToken);

            return Result.Ok();
        }
    }
}