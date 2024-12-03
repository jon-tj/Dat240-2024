using FluentResults;
using MediatR;
using Pictify.Features.ImageGuessingGame.Data;

namespace Pictify.Features.ImageGuessingGame.Application;

public class AddPlayerToGame {
    public record Request(Guid GameId, Guid PlayerId) : IRequest<Result>;
    public class Handler(GameContext db) : IRequestHandler<Request, Result> {
        private readonly GameContext _db = db ?? throw new ArgumentNullException(nameof(db));
        public async Task<Result> Handle(Request request, CancellationToken cancellationToken)
        {
            var game = await _db.Games
                .FindAsync([request.GameId], cancellationToken);

            if (game is null)
            {
                return Result.Fail($"Could not find game {request.GameId}");
            }

            var result = game.AddPlayer(request.PlayerId);
            if (result.IsFailed) 
                return result;

            await _db.SaveChangesAsync(cancellationToken);
            return Result.Ok();
        }
    }
}
