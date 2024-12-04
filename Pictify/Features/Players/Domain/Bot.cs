namespace Pictify.Features.Players.Domain;

internal class Bot(string name, Guid gameId) : BasePlayer(name, gameId)
{
    public Bot(Guid gameId) : this("Bot", gameId) { }
}