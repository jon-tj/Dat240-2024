using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.Players.Data;

namespace Pictify.Features.Players.Application;

public class GetPlayersByGameId {
    public record Request(Guid GameId) : IRequest<Result<PlayerDto[]>>;
    public class Handler(PlayerContext db) : IRequestHandler<Request, Result<PlayerDto[]>> {
        private readonly PlayerContext _db = db ?? throw new ArgumentNullException(nameof(db));
        public async Task<Result<PlayerDto[]>> Handle(Request request, CancellationToken cancellationToken)
        {
            return Result.Ok(await _db.Players
                .Where(p => p.GameId == request.GameId).Select(p=>new PlayerDto(p)).ToArrayAsync());
        }
    }
}
