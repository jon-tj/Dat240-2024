using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.ImageGuessingGame.Data;

namespace Pictify.Features.ImageGuessingGame.Application;

/// <summary>
/// Gets the n most recent games from the database. n is specified in the request.
/// <summary>
public class GetRecentGames
{
    public record Request(uint Count) : IRequest<Result<List<GameDto>>>;

    public class Handler(GameContext db) : IRequestHandler<Request, Result<List<GameDto>>>
    {
        private readonly GameContext _db = db ?? throw new ArgumentNullException(nameof(db));
        public async Task<Result<List<GameDto>>> Handle(Request request, CancellationToken cancellationToken)
        {
            var games = await _db.Games
                .ToListAsync(cancellationToken);  
                
            var recentGames = games
                .OrderByDescending(g => g.CreatedAt) 
                .Take((int)request.Count)
                .Select(g => new GameDto(g))
                .ToList();
            
            return Result.Ok(recentGames);
        }
    }
}