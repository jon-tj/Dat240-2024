using Pictify.Features.Users.Application;
namespace Pictify.Features.ImageGuessingGame.Domain;

class Human : BasePlayer
{
    public Human(UserDto user) : base(user.Username, user.Id) { }
    override public bool IsHuman => false;
    public Human(){} // Empty constructor for EF

}