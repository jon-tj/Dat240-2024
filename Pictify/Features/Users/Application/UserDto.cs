using Pictify.Features.Users.Domain;

namespace Pictify.Features.Users.Application;
public class UserDto
{
    public Guid Id;
    public string Username;
    public string Email;
    public DateTime RegisterDate;
    public Guid ActiveGameId;
    public Guid UserId;

    public UserDto(Guid id, string username, string email, DateTime registerDate)
    {
        Id = id;
        Username = username;
        Email = email;
        RegisterDate = registerDate;
        ActiveGameId = Guid.Empty;
    }
    
    public UserDto(User user)
    {
        Id = user.Id;
        Username = user.Username ?? "";
        Email = user.Email ?? "";
        RegisterDate = user.RegisterDate;
        ActiveGameId = user.ActiveGameId;
    }
}