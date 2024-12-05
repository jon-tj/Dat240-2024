using MediatR;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.Users.Domain;
using Microsoft.AspNetCore.Identity;
using Pictify.SharedKernel;

namespace Pictify.Features.Users.Data;
public class UserContext : DbContext
{
    private readonly IMediator _mediator;

    public UserContext(DbContextOptions<UserContext> options, IMediator mediator)
        : base(options)
    {
        _mediator = mediator;
    }

    public DbSet<User> Users { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<User>().Property(u => u.Username).HasConversion(
            v => v.Value,
            v => Username.CreateUnsafe(v)
        );
        modelBuilder.Entity<User>().Property(u => u.Email).HasConversion(
            v => v.Value,
            v => Email.CreateUnsafe(v)
        );
        modelBuilder.Entity<User>().Property(u => u.HashedPassword).HasConversion(
            v => v.Value,
            v => HashedPassword.CreateUnsafe(v)
        );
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
            await _mediator.Publish(domainEvent, cancellationToken);
        }

        return result;
    }

};
