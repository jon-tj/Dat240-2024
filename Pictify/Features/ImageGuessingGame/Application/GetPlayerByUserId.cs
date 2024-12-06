using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.ImageGuessingGame.Data;

namespace Pictify.Features.ImageGuessingGame.Application;

/// <summary>
/// Get the game a player is in.
/// </summary>
public class GetPlayerByUserId {
    public record Request(Guid UserId) : IRequest<Result<PlayerDto>>;
    public class Handler(GameContext db) : IRequestHandler<Request, Result<PlayerDto>> {
        private readonly GameContext _db = db ?? throw new ArgumentNullException(nameof(db));
        public async Task<Result<PlayerDto>> Handle(Request request, CancellationToken cancellationToken)
        {
            var pl = await _db.Players
                .Where(g => g.UserId == request.UserId)
                .SingleOrDefaultAsync(cancellationToken);
            return pl switch
            {
                null => Result.Fail($"Player with UserId {request.UserId} nto found."),
                _ => Result.Ok(new PlayerDto(pl))
            };
        }
    }
}
