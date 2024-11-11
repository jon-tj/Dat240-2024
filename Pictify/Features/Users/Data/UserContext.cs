
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.Users.Domain;
using Pictify.SharedKernel;

// using Ten.Features.Users.Domain;
// using Ten.SharedKernel;

namespace Pictify.Features.Users.Data;

public class UserContext(DbContextOptions options, IMediator mediator) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    //date.db
    
    public async override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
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
