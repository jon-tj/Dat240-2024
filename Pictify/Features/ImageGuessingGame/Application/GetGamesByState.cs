using FluentResults;
using MediatR;
using Pictify.Features.ImageGuessingGame.Data;
using Pictify.Features.ImageGuessingGame.Domain;
using static Pictify.Features.ImageGuessingGame.Domain.Game;

namespace Pictify.Features.ImageGuessingGame.Application;

public class GetGamesByState {
    public record Request(GameState state) : IRequest<Result<Game[]>>;
    public class Handler(GameContext db) : IRequestHandler<Request, Result<Game[]>> {
        private readonly GameContext _db = db ?? throw new ArgumentNullException(nameof(db));
        public async Task<Result<Game[]>> Handle(Request request, CancellationToken cancellationToken)
        {
            Game[] games = _db.Games.Where(o => o.State == request.state).ToArray();
            return Result.Ok(games);
        }
    }
}
