
using Pictify.SharedKernel;

namespace Pictify.Features.Users.Domain;

public class User : BaseEntity<Guid> 
{
    // name, default value, password, email, registerdate
    public new Guid Id { get; set;}
    public required string Name { get; set;}
    public required string Password { get; set; }
    public string Email { get; set;} = null!;
    public DateTime RegisterDate { get; set;} = DateTime.Now;
}
