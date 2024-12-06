using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.ImageGuessingGame.Data;

namespace Pictify.Features.ImageGuessingGame.Application;

/// <summary>
/// Gets a game from the database with the specified id.
/// </summary>
public class GetGameById {
    public record Request(Guid GameId) : IRequest<Result<GameDto>>;
    public class Handler(GameContext db) : IRequestHandler<Request, Result<GameDto>> {
        private readonly GameContext _db = db ?? throw new ArgumentNullException(nameof(db));
        public async Task<Result<GameDto>> Handle(Request request, CancellationToken cancellationToken)
        {
            var game = await _db.Games
                .SingleOrDefaultAsync(g => g.Id == request.GameId, cancellationToken);
            
            return game switch
            {
                null => Result.Fail<GameDto>($"Game with id {request.GameId} not found."),
                _ => Result.Ok(new GameDto(game))
            };
        }
    }
}
