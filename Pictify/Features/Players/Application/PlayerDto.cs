using Pictify.Features.Players.Domain;

namespace Pictify.Features.Players.Application;

public class PlayerDto{
    public string Name;
    public Guid? UserId;
    public Guid Id;
    public bool IsHuman;
    public Guid GameId;
    public int Score;
    public PlayerState State;

    public PlayerDto(string name, Guid? userId, Guid gameId, int score, PlayerState state)
    {
        Name = name;
        UserId = userId;
        IsHuman = userId is not null;
        GameId = gameId;
        Score = score;
        State = state;
        Id = Guid.Empty;
    }
    public PlayerDto(BasePlayer player){
        Name = player.Name;
        UserId = player.UserId;
        IsHuman = player.IsHuman;
        GameId = player.GameId;
        Score = player.Score;
        State = player.State;
        Id = player.Id;
    }
}