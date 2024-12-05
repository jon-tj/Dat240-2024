using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.ImageGuessingGame.Data;
using Pictify.Features.ImageGuessingGame.Domain;
using static Pictify.Features.ImageGuessingGame.Domain.Game;

namespace Pictify.Features.ImageGuessingGame.Application;

/// <summary>
/// Find all games in a subset of states.
/// </summary>
public class GetGamesByState {
    public record Request(GameState[] state) : IRequest<Result<GameDto[]>>;
    public class Handler(GameContext db) : IRequestHandler<Request, Result<GameDto[]>> {
        private readonly GameContext _db = db ?? throw new ArgumentNullException(nameof(db));
        public async Task<Result<GameDto[]>> Handle(Request request, CancellationToken cancellationToken)
        {
            if (_db.Games == null)
            {
                return Result.Fail("Games collection is null");
            }
            Game[] games = await _db.Games.Where(o => request.state.Contains(o.State)).ToArrayAsync();
            GameDto[] dtos = new GameDto[games.Length];
            for(int i=0; i<games.Length; i++)
                dtos[i] = games[i];

            return Result.Ok(dtos);
        }
    }
}
