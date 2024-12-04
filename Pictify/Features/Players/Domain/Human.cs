using Pictify.Features.ImageGuessingGame.Application;
using Pictify.Features.Users.Application;
namespace Pictify.Features.Players.Domain;

class Human : BasePlayer
{
    public Human(UserDto user, GameDto game) : base(user.Username,game.Id,user.UserId) {}
    public Human(){}
}