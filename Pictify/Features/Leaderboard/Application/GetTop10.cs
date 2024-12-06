using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.Leaderboard.Data;

namespace Pictify.Features.Leaderboard.Application;

/// <summary>
/// Gets the top 10 leaderboard entries from the database ordered by score.
/// </summary>
public class GetTop10
{
    public record Request() : IRequest<Result<List<LeaderboardEntryDto>>>;
    
    public record LeaderboardEntryDto(
        Guid UserId,
        string Username,
        int Score,
        int Rank);

    public class Handler(LeaderboardContext db) : IRequestHandler<Request, Result<List<LeaderboardEntryDto>>>
    {
        private readonly LeaderboardContext _db = db ?? throw new ArgumentNullException(nameof(db));

        public async Task<Result<List<LeaderboardEntryDto>>> Handle(
            Request request,
            CancellationToken cancellationToken)
        {
            try
            {
                if (_db.LeaderboardEntries == null)
                {
                    return Result.Fail(new Error("Leaderboard entries not found"));
                }

                var top10 = await _db.LeaderboardEntries
                    .OrderByDescending(x => x.Score)
                    .Where(x => x.Score > 0)
                    .Take(10)
                    .Select(entry => new LeaderboardEntryDto(
                        entry.UserId,
                        entry.Username,
                        entry.Score,
                        0))
                    .ToListAsync(cancellationToken);

                for (var i = 0; i < top10.Count; i++)
                {
                    top10[i] = top10[i] with { Rank = i + 1 };
                }

                return Result.Ok(top10);
            }
            catch (Exception ex)
            {
                return Result.Fail(new Error("Failed to retrieve leaderboard entries")
                    .CausedBy(ex));
            }
        }
    }
}