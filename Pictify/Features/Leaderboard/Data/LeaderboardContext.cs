using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.Leaderboard.Domain;
using Pictify.SharedKernel;

namespace Pictify.Features.Leaderboard.Data;

/// <summary>
/// The database context for the Leaderboard domain.
/// </summary>
public class LeaderboardContext(DbContextOptions<LeaderboardContext> options, IMediator mediator) : DbContext(options)
{
    
    public DbSet<LeaderboardEntry>? LeaderboardEntries { get; set; }
    
    
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var domainEntities = ChangeTracker
            .Entries<BaseEntity<Guid>>()
            .Where(x => x.Entity.DomainEvents.Any())
            .ToArray();

        var domainEvents = domainEntities
            .SelectMany(x => x.Entity.DomainEvents)
            .ToArray();

        foreach (var entity in domainEntities)
        {
            entity.Entity.ClearDomainEvents();
        }

        var result = await base.SaveChangesAsync(cancellationToken);

        foreach (var domainEvent in domainEvents)
        {
            await mediator.Publish(domainEvent, cancellationToken);
        }

        return result;
    }
}