using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.ImageGuessingGame.Data;
using Pictify.Features.ImageGuessingGame.Domain;

namespace Pictify.Features.ImageGuessingGame.Application;

public class CreateGame {
    public record Request(int maxPlayerCount=8, string hostName="") : IRequest<Result<Game>>;
    public class Handler(GameContext db) : IRequestHandler<Request, Result<Game>> {
        private readonly GameContext _db = db ?? throw new ArgumentNullException(nameof(db));
        public async Task<Result<Game>> Handle(Request request, CancellationToken cancellationToken)
        {
            Game game = new Game(request.maxPlayerCount);
            game.HostName = request.hostName;
            _db.Games.Add(game);
            await _db.SaveChangesAsync(cancellationToken);
            return Result.Ok(game);
        }
    }
}
