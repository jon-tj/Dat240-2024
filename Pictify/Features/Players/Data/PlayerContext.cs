using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.Players.Domain;
using Pictify.SharedKernel;

namespace Pictify.Features.ImageGuessingGame.Data;

public class PlayerContext(DbContextOptions<PlayerContext> options, IMediator mediator) : DbContext(options)
{
    public DbSet<BasePlayer> Players { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Use Table-Per-Hierarchy (TPH) mapping by default
        modelBuilder.Entity<Human>();
        modelBuilder.Entity<Bot>();
        
        // Optionally, you can customize the discriminator column
        modelBuilder.Entity<BasePlayer>()
            .HasDiscriminator<string>("PlayerType")
            .HasValue<Human>("Human")
            .HasValue<Bot>("Bot");

        base.OnModelCreating(modelBuilder);
    }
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