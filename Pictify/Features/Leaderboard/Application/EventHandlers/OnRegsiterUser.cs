using MediatR;
using Pictify.Features.Leaderboard.Data;
using Pictify.Features.Leaderboard.Domain;
using Pictify.Features.Users.Application.Services;

namespace Pictify.Features.Leaderboard.Application.EventHandlers;

// TODO: Remove this once we have an OnGameFinished event or similar
public class OnRegisterUser(LeaderboardContext db) : INotificationHandler<UserRegisteredEvent> 
{
    public Task Handle(UserRegisteredEvent registerEvent, CancellationToken cancellationToken)
    {
        var leaderboardEntry = new LeaderboardEntry(registerEvent.UserId, registerEvent.Username);
        db.LeaderboardEntries.Add(leaderboardEntry);
        return db.SaveChangesAsync(cancellationToken);
    }
}