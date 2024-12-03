using static Pictify.Features.ImageGuessingGame.Domain.Game;

namespace Pictify.Features.ImageGuessingGame.Domain;

public class GameDto {
    
    public int CurrentRoundNumber { get; init; }
    public Guid Id;
    public List<Guid> PlayerIds { get; init; } = new ();
    public string Name {get; init;} = "";
    public int MaxPlayerCount { get; init; }
    public GameState State;
    public Guid? CurrentImageId;
    public bool HasVacantSpot(){
        return PlayerIds.Count < MaxPlayerCount;
    }
    public GameDto(Game game){
        CurrentRoundNumber = game.CurrentRoundNumber;
        Id = game.Id;
        PlayerIds = game.PlayerIds;
        Name = game.Name;
        MaxPlayerCount = game.MaxPlayerCount;
        State = game.State;

        CurrentImageId = game.CurrentImageId;
    }
    public static implicit operator GameDto(Game g) => new(g);
}