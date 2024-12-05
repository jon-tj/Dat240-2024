using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.ImageGuessingGame.Data;

namespace Pictify.Features.ImageGuessingGame.Application;

/// <summary>
/// Get the game a player is in.
/// </summary>
public class GetGameByPlayerId {
    public record Request(Guid PlayerId) : IRequest<Result<GameDto>>;
    public class Handler(GameContext db) : IRequestHandler<Request, Result<GameDto>> {
        private readonly GameContext _db = db ?? throw new ArgumentNullException(nameof(db));
        public async Task<Result<GameDto>> Handle(Request request, CancellationToken cancellationToken)
        {
            var game = await _db.Games
                .Include(g => g.Identities)
                .Where(g => g.Identities.Any(i => i.PlayerId == request.PlayerId))
                .SingleOrDefaultAsync(cancellationToken);
            
            return game switch
            {
                null => Result.Fail<GameDto>($"Game with player id {request.PlayerId} not found."),
                _ => Result.Ok(new GameDto(game))
            };
        }
    }
}
