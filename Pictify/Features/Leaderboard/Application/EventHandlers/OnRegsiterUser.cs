using MediatR;
using Pictify.Features.Leaderboard.Data;
using Pictify.Features.Leaderboard.Domain;
using Pictify.Features.Users.Application.Events;
using Pictify.Features.Users.Application.Services;
using Pictify.Features.Users.Domain;

namespace Pictify.Features.Leaderboard.Application.EventHandlers;

// TODO: Remove this once we have an OnGameFinished event or similar
public class OnRegisterUser(LeaderboardContext db) : INotificationHandler<UserCreatedEvent> 
{
    public Task Handle(UserCreatedEvent e, CancellationToken cancellationToken)
    {
        var leaderboardEntry = new LeaderboardEntry(e.User.Id, e.User.Username);
        db.LeaderboardEntries.Add(leaderboardEntry);
        return db.SaveChangesAsync(cancellationToken);
    }
}