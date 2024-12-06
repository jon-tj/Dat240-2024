namespace Pictify.Features.Players.Domain;

internal class Bot(Guid gameId, string name="Bot") : BasePlayer(name, gameId, state:PlayerState.Ready){}