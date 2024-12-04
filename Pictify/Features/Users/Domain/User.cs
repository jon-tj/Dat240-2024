using Pictify.Features.Users.Application;
using Pictify.Features.Users.Application.Events;
using Pictify.SharedKernel;

namespace Pictify.Features.Users.Domain;

public class User : BaseEntity<Guid>
{
    public string Username { get; private set; }
    public string Email { get; private set; }
    public string PasswordHash { get; private set; }
    public Guid ActiveGameId { get; set; } = Guid.Empty;
    public DateTime RegisterDate { get; private init; }

    public int Score { get; set; }
    public int NumberGamesPlayed { get; set; }
    
    public static User Create(string username, string password, string email)
    {
        return new User(
            username,
            BCrypt.Net.BCrypt.HashPassword(password),
            email
        );
    }
    
    // Constructor for EF core to create the entity. Since we can't hash the password here.
    // Ef core reasons :|
    private User(string username, string passwordHash, string email)
    {
        Id = Guid.NewGuid();
        Username = username;
        Email = email;
        PasswordHash = passwordHash;
        RegisterDate = DateTime.Now;

        AddDomainEvent(new UserCreatedEvent(new UserDto(Id, Username, Email, RegisterDate)));
    }
    
    public bool VerifyPassword(string password)
    {
        Console.WriteLine("PASSWORD HASH:"+PasswordHash);
        return BCrypt.Net.BCrypt.Verify(password, PasswordHash);
    }
}
