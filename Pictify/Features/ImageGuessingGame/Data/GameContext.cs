using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.ImageGuessingGame.Domain;
using Pictify.Features.ImageGuessingGame.Domain.Players;
using Pictify.SharedKernel;

namespace Pictify.Features.ImageGuessingGame.Data;

public class GameContext(DbContextOptions<GameContext> options, IMediator mediator) : DbContext(options)
{
    public DbSet<Game> Games { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configure the inheritance strategy (TPH is default, but this makes it explicit)
        modelBuilder.Entity<BasePlayer>()
            .HasDiscriminator<string>("PlayerType")
            .HasValue<Human>("Human")
            .HasValue<Bot>("Bot");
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