using Pictify.Features.ImageGuessingGame.Application.Services;

namespace Pictify.Features.ImageGuessingGame.Domain.Players;
class Bot : BasePlayer
{
    public Bot()
    {
        Name = "Bot";
    }
    public Bot(string name):base(name){}

}