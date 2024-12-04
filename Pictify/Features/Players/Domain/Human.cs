using Pictify.Features.Users.Application;
namespace Pictify.Features.Players.Domain;

internal class Human : BasePlayer
{
    private Human(string name, Guid gameId, Guid? userId) : base(name, gameId, userId) { }
    
    public Human(UserDto user, Guid gameId) : this(user.Username, gameId, user.Id) { }
}