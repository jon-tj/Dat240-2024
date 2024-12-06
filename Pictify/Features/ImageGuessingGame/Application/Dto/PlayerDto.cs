using Pictify.Features.ImageGuessingGame.Domain;

namespace Pictify.Features.ImageGuessingGame.Application;

public class PlayerDto{
    public string Name { get; set; }
    public Guid? UserId { get; set; }
    public Guid Id { get; set; }
    public bool IsHuman { get; set; }
    public Guid GameId { get; set; }
    public int Score { get; set; }
    public PlayerState State { get; set; }

    public PlayerDto(string name, Guid? userId, Guid gameId, int score, PlayerState state)
    {
        Name = name;
        UserId = userId;
        IsHuman = userId is not null && userId!=Guid.Empty;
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