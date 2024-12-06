using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.ImageGuessingGame.Domain;
using Pictify.SharedKernel;

namespace Pictify.Features.ImageGuessingGame.Data;

public class GameContext(DbContextOptions<GameContext> options, IMediator mediator) : DbContext(options)
{
    public DbSet<Game> Games { get; set; }
    public DbSet<BasePlayer> Players { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Game>()
            .HasMany(g => g.Players)
            .WithOne()
            .IsRequired();
            
        // Use Table-Per-Hierarchy (TPH) mapping by default
        modelBuilder.Entity<Human>();
        modelBuilder.Entity<Bot>();
        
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