using Pictify.Features.ImageGuessingGame.Application;

namespace Pictify.Features.Players.Domain;
class Bot : BasePlayer
{
    public Bot(GameDto game) : base("Bot",game.Id) {}
    public Bot(){}

}