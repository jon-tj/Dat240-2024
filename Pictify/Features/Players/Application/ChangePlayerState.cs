using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.Players.Domain;
using Pictify.Features.Players.Data;

namespace Pictify.Features.ImageGuessingGame.Application;

class ChangePlayerState {
    public record Request(Guid playerId, PlayerState state) : IRequest<Result>;
    public class Handler(PlayerContext db) : IRequestHandler<Request, Result> {
        private readonly PlayerContext _db = db ?? throw new ArgumentNullException(nameof(db));
        public async Task<Result> Handle(Request request, CancellationToken cancellationToken)
        {
            if (_db.Players == null)
                return Result.Fail("Players collection is null");

            var pl = await _db.Players.Where(p => p.Id == request.playerId).FirstOrDefaultAsync();

            if (pl is null)
                return Result.Fail("Player not found");

            pl.State = request.state; // Assign the parsed enum value to the player's state

            await _db.SaveChangesAsync(cancellationToken);

            return Result.Ok();
        }
    }
}