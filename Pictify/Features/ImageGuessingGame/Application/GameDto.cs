using static Pictify.Features.ImageGuessingGame.Domain.Game;

namespace Pictify.Features.ImageGuessingGame.Domain;

public class GameDto {
    
    public int CurrentRoundNumber { get; init; }
    public int NumberOfRoundsToPlay { get; set; }
    public bool OracleRotate { get; set; }
    public Guid Id;
    public List<Guid> PlayerIds { get; init; } = [];
    public int NumberOfBots {get; set;}
    public Guid OracleId { get; init; } = Guid.Empty;
    public string Name {get; init;} = "";
    public int MaxPlayerCount { get; init; }
    public GameState State { get; set; }
    public Guid? CurrentImageId;
    public bool HasVacantSpot(){
        // PlayerIds only contains the Ids of real players.
        // The number of bots should not change the player count we're allowed to have :)
        return PlayerIds.Count < MaxPlayerCount;
    }
    public GameDto(){}
    public GameDto(Game game){
        CurrentRoundNumber = game.CurrentRoundNumber;
        NumberOfRoundsToPlay = game.NumberOfRoundsToPlay;
        Id = game.Id;
        PlayerIds = game.PlayerIds;
        NumberOfBots = game.NumberOfBots;
        if(game.PlayerOracleIndex>=game.PlayerIds.Count)
            OracleId=Guid.Empty;
        else
            OracleId = game.PlayerIds[game.PlayerOracleIndex];
        OracleRotate = game.OracleRotate;
        Name = game.Name;
        MaxPlayerCount = game.MaxPlayerCount;
        State = game.State;

        CurrentImageId = game.CurrentImageId;
    }
    public static implicit operator GameDto(Game g) => new(g);
}