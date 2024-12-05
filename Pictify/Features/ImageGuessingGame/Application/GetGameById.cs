using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.ImageGuessingGame.Data;
using Pictify.Features.ImageGuessingGame.Domain;

namespace Pictify.Features.ImageGuessingGame.Application;

public class GetGameById {
    public record Request(Guid GameId) : IRequest<Result<GameDto>>;
    public class Handler(GameContext db) : IRequestHandler<Request, Result<GameDto>> {
        private readonly GameContext _db = db ?? throw new ArgumentNullException(nameof(db));
        public async Task<Result<GameDto>> Handle(Request request, CancellationToken cancellationToken)
        {
            if (_db.Games == null)
            {
                return Result.Fail("Games collection is null");
            }

            Game? game = await _db.Games
                .Where(o => o.Id == request.GameId)
                .SingleOrDefaultAsync(cancellationToken);

            if(game is null){
                return Result.Fail($"Could not find game {request.GameId}");
            }
            
            return Result.Ok(new GameDto(game));
        }
    }
}
