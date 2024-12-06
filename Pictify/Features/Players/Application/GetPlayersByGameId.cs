using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.Players.Data;

namespace Pictify.Features.Players.Application;

/// <summary>
/// Retrieves all players associated with a specific game ID.
/// </summary>
public class GetPlayersByGameId {
    public record Request(Guid GameId) : IRequest<Result<PlayerDto[]>>;
    public class Handler(PlayerContext db) : IRequestHandler<Request, Result<PlayerDto[]>> {
        private readonly PlayerContext _db = db ?? throw new ArgumentNullException(nameof(db));
        public async Task<Result<PlayerDto[]>> Handle(Request request, CancellationToken cancellationToken)
        {
            var players = _db.Players;
            if (players == null)
            {
                return Result.Fail("Players not found");
            }

            return Result.Ok(await players
                .Where(p => p.GameId == request.GameId).Select(p => new PlayerDto(p)).ToArrayAsync());
        }
    }
}
