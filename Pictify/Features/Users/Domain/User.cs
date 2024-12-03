using Pictify.Features.Users.Application;
using Pictify.SharedKernel;

namespace Pictify.Features.Users.Domain;

public record UserCreatedEvent(UserDto User) : IDomainEvent;

public class User : IdentityBaseEntity
{
    public Guid ActiveGameId {get;set;} = Guid.Empty;
    public User() {}
    
    public User(string username, string passwordHash, string email)
    {
        UserName = username;
        PasswordHash = passwordHash;
        Email = email;
        
        var userCreated = new UserCreatedEvent(new UserDto(UserName, Email, RegisterDate));
        AddDomainEvent(userCreated);
    }
    public DateTime RegisterDate { get; init; } = DateTime.UtcNow;
}