using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.ImageGuessingGame.Data;
using Pictify.Features.ImageGuessingGame.Domain;

namespace Pictify.Features.ImageGuessingGame.Application;

public class GetGameById {
    public record Request(Guid gameId) : IRequest<Result<Game>>;
    public class Handler(GameContext db) : IRequestHandler<Request, Result<Game>> {
        private readonly GameContext _db = db ?? throw new ArgumentNullException(nameof(db));
        public async Task<Result<Game>> Handle(Request request, CancellationToken cancellationToken)
        {
            Game? game = await _db.Games
                .Where(o => o.Id == request.gameId)
                .SingleOrDefaultAsync(cancellationToken);

            if(game is null){
                return Result.Fail($"Could not find game {request.gameId}");
            }
            
            return Result.Ok(game);
        }
    }
}
