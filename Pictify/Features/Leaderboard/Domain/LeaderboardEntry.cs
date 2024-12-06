using Pictify.SharedKernel;

namespace Pictify.Features.Leaderboard.Domain;

/// <summary>
/// Represents an entry in the leaderboard domain.
/// </summary>
public class LeaderboardEntry : BaseEntity<Guid>
{
    public Guid UserId { get; private set; }
    public string Username { get; private set; }
    public int Score { get; private set; }
    
    public LeaderboardEntry(Guid userId, string username)
    {
        UserId = userId;
        Username = username;
        Score = 0;
    }
}