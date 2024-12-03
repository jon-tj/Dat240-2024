using Pictify.Features.Users.Domain;

namespace Pictify.Features.Users.Application;
public class UserDto
{
    public string Username;
    public string Email;
    public DateTime RegisterDate;
    public Guid ActiveGameId;

    public UserDto(string username, string email, DateTime registerDate)
    {
        Username = username;
        Email = email;
        RegisterDate = registerDate;
        ActiveGameId = Guid.Empty;
    }
    
    public UserDto(User user)
    {
        Username = user.UserName ?? "";
        Email = user.Email ?? "";
        RegisterDate = user.RegisterDate;
        ActiveGameId = user.ActiveGameId;
    }
}