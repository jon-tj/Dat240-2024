using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.Players.Application;
using Pictify.Features.Players.Data;

namespace Pictify.Features.ImageGuessingGame.Application;

public class GetPlayerByUserId {
    public record Request(Guid userId) : IRequest<Result<PlayerDto>>;
    public class Handler(PlayerContext db) : IRequestHandler<Request, Result<PlayerDto>> {
        private readonly PlayerContext _db = db ?? throw new ArgumentNullException(nameof(db));
        public async Task<Result<PlayerDto>> Handle(Request request, CancellationToken cancellationToken)
        {
            var pl = await _db.Players
                .Where(p => p.UserId == request.userId).Select(p=>new PlayerDto(p)).FirstOrDefaultAsync();
            if(pl is null) return Result.Fail("Player not found!");
            return Result.Ok(pl);
        }
    }
}
