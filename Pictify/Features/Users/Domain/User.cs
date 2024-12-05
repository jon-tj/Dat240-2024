using Pictify.Features.Users.Application;
using Pictify.Features.Users.Application.Events;
using Pictify.SharedKernel;

namespace Pictify.Features.Users.Domain;

public sealed class User : BaseEntity<Guid>
{
    public Username Username { get; private set; }
    public Email Email { get; private set; }
    public HashedPassword HashedPassword { get; private set; }
    public Guid ActiveGameId { get; set; } = Guid.Empty;
    public DateTime RegisterDate { get; private init; }

    public int Score { get; set; }
    public int NumberGamesPlayed { get; set; }
    
    public User(Username username, Email email, HashedPassword hashedPassword)
    {
        Id = Guid.NewGuid();
        Username = username;
        Email = email;
        HashedPassword = hashedPassword;
        RegisterDate = DateTime.Now;

        AddDomainEvent(new UserCreatedEvent(new UserDto(Id, Username.Value, Email.Value, RegisterDate)));
    }
}
