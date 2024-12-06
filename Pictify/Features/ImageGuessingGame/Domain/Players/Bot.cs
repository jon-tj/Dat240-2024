using Pictify.Features.ImageGuessingGame.Application;

namespace Pictify.Features.ImageGuessingGame.Domain;

class Bot : BasePlayer{
    public Bot(string name) : base(name, state:PlayerState.Ready){}
    override public bool IsHuman => false;
}