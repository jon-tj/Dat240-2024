using Pictify.Features.ImageGuessingGame.Application;

namespace Pictify.Features.Players.Domain;
class Bot : BasePlayer
{
    public Bot(Guid gameId) : base("Bot", gameId) {}
    public Bot(){}

}