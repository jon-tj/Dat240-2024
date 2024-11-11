
using System.ComponentModel.DataAnnotations;
using Pictify.SharedKernel;

namespace Pictify.Features.Users.Domain;

public record UserCreatedEvent(User User) : IDomainEvent;

public class User : BaseEntity<Guid>
{
    public User(string name, string password, string email)
    {
        Name = name;
        Password = password;
        Email = email;
        var userCreated = new UserCreatedEvent(this);
        AddDomainEvent(userCreated);
    }
    
    [MaxLength(50)]
    public string Name { get; set;}
    
    [MaxLength(50)]
    public string Password { get; set; }
    
    [MaxLength(50), EmailAddress]
    public string Email { get; set;}
    public DateTime RegisterDate { get; init;} = DateTime.UtcNow;
}
