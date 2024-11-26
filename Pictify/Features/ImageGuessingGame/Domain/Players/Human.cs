using Pictify.Features.Users.Domain;

namespace Pictify.Features.ImageGuessingGame.Domain.Players;

class Human : BasePlayer
{
    public Human(UserDto user)
    {
        Name = user.Username;
    }
    public Human(string name):base(name){}
    public Human(){}
}