using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.ImageGuessingGame.Data;

namespace Pictify.Features.ImageGuessingGame.Application;

public class SelectGameImagePart {
    public record Request(Guid GameId, Guid ImagePartId) : IRequest<Result>;
    public class Handler(GameContext db) : IRequestHandler<Request, Result> {
        private readonly GameContext _db = db ?? throw new ArgumentNullException(nameof(db));
        public async Task<Result> Handle(Request request, CancellationToken cancellationToken)
        {
            var game = await _db.Games
                .SingleOrDefaultAsync(g => g.Id == request.GameId, cancellationToken);
            if(game is null){
                return Result.Fail("No game found!");
            }
            game.AddImagePart(request.ImagePartId);
            await _db.SaveChangesAsync();
            return Result.Ok();
        }
    }
}
