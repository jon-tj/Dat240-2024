using Pictify.Features.ImageGuessingGame.Application;
using Pictify.Features.Users.Application;
namespace Pictify.Features.Players.Domain;

class Human : BasePlayer
{
    public Human(UserDto user, Guid gameId) : base(user.Username,gameId,user.Id) {}
    public Human(){}
}