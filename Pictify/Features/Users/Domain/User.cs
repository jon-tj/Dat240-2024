using Pictify.SharedKernel;

namespace Pictify.Features.Users.Domain;

public record UserCreatedEvent(User User) : IDomainEvent;

public class User : IdentityBaseEntity
{
    public record UserCreatedEvent(User User) : IDomainEvent;
    public Guid ActiveGameId {get;set;} = Guid.Empty;
    public User() {}
    
    public User(string username, string passwordHash, string email)
    {
        UserName = username;
        PasswordHash = passwordHash;
        Email = email;
        
        var userCreated = new UserCreatedEvent(this);
        AddDomainEvent(userCreated);
    }
    public DateTime RegisterDate { get; init; } = DateTime.UtcNow;
}