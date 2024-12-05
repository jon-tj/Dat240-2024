using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.Players.Data;

namespace Pictify.Features.Players.Application;

public class GetPlayerByUserId {
    public record Request(Guid UserId) : IRequest<Result<PlayerDto?>>;
    public class Handler(PlayerContext db) : IRequestHandler<Request, Result<PlayerDto?>> {
        private readonly PlayerContext _db = db ?? throw new ArgumentNullException(nameof(db));
        public async Task<Result<PlayerDto?>> Handle(Request request, CancellationToken cancellationToken)
        {
            if (_db.Players == null) return Result.Fail("Player data source is not available.");
            var pl = await _db.Players
                .Where(p => p.UserId == request.UserId).Select(p=>new PlayerDto(p)).FirstOrDefaultAsync();
            if(pl is null) return Result.Fail("Player not found!");
            return Result.Ok<PlayerDto?>(pl);
        }
    }
}
