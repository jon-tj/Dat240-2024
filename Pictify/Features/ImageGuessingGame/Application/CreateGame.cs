using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.ImageGuessingGame.Data;
using Pictify.Features.ImageGuessingGame.Domain;

namespace Pictify.Features.ImageGuessingGame.Application;

public class CreateGame {
    public record Request(int maxPlayerCount=8, string name="") : IRequest<Result<GameDto>>;
    public class Handler(GameContext db) : IRequestHandler<Request, Result<GameDto>> {
        private readonly GameContext _db = db ?? throw new ArgumentNullException(nameof(db));
        public async Task<Result<GameDto>> Handle(Request request, CancellationToken cancellationToken)
        {
            Game game = new(request.maxPlayerCount)
            {
                Name = request.name
            };

            Game? existingGameWithName = game;
            for (int i = 1; i < 100; i++)
            {
                existingGameWithName = await _db.Games
                    .Where(o => o.Name == game.Name)
                    .SingleOrDefaultAsync(cancellationToken);
                if(existingGameWithName is not null)
                    game.Name=request.name + i;
                else
                    break;
            }

            _db.Games.Add(game);
            await _db.SaveChangesAsync(cancellationToken);
            return Result.Ok(new GameDto(game));
        }
    }
}
