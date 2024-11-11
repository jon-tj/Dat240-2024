using System.ComponentModel.DataAnnotations;
using Pictify.SharedKernel;

namespace Pictify.Features.Users.Domain;

public record UserCreatedEvent(User User) : IDomainEvent;

public class User : BaseEntity<Guid>
{
    public User(string username, string passwordHash, string email)
    {
        Username = username;
        PasswordHash = passwordHash;
        Email = email;
        var userCreated = new UserCreatedEvent(this);
        AddDomainEvent(userCreated);
    }
    
    [MaxLength(50)]
    public string Username { get; set; }
    
    [MaxLength(50)]
    public string PasswordHash { get; set; }
    
    [MaxLength(50), EmailAddress]
    public string Email { get; set; }
    public DateTime RegisterDate { get; init; } = DateTime.UtcNow;
}