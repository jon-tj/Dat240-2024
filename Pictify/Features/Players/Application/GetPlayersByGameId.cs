using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.ImageGuessingGame.Data;
using Pictify.Features.ImageGuessingGame.Domain;
using Pictify.Features.Players.Application;
using Pictify.Features.Players.Data;

namespace Pictify.Features.ImageGuessingGame.Application;

public class GetPlayersByGameId {
    public record Request(Guid gameId) : IRequest<Result<PlayerDto[]>>;
    public class Handler(PlayerContext db) : IRequestHandler<Request, Result<PlayerDto[]>> {
        private readonly PlayerContext _db = db ?? throw new ArgumentNullException(nameof(db));
        public async Task<Result<PlayerDto[]>> Handle(Request request, CancellationToken cancellationToken)
        {
            return Result.Ok(await _db.Players
                .Where(p => p.GameId == request.gameId).Select(p=>new PlayerDto(p)).ToArrayAsync());
        }
    }
}
