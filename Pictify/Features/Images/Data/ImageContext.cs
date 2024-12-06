using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.SharedKernel;
using Pictify.Features.Images.Domain;


namespace Pictify.Features.Images.Data;

/// <summary>
/// The database context for the Images domain.
/// </summary>
public class ImageContext(DbContextOptions<ImageContext> options, IMediator mediator) : DbContext(options)
{
    public DbSet<Image> Images { get; set; }
    public DbSet<ImagePart> ImageParts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Image>()
            .HasMany(i => i.ImageParts)
            .WithOne()
            .IsRequired();
        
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