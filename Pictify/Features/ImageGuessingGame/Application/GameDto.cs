using Pictify.Features.ImageGuessingGame.Domain;

namespace Pictify.Features.ImageGuessingGame.Application;

/// <summary>
/// Represents a Game in database.
/// </summary>
public class GameDto {
    
    public int CurrentRoundNumber { get; init; }
    public int NumberOfRoundsToPlay { get; set; }
    public bool OracleRotate { get; set; }
    public Guid Id;
    public Guid[] PlayerIds { get; init; } = [];
    public int NumberOfBots {get; set;}
    public Guid OracleId { get; init; } = Guid.Empty;
    public string Name {get; init;} = "";
    public int MaxPlayerCount { get; init; }
    public Game.GameState State { get; set; }
    public Guid CurrentImageId;
    public bool HasVacantSpot;
    public GameDto(){}
    public GameDto(Game game){
        CurrentRoundNumber = game.CurrentRoundNumber;
        NumberOfRoundsToPlay = game.NumberOfRoundsToPlay;
        Id = game.Id;
        PlayerIds = game.Identities.Select(i=>i.PlayerId).ToArray();
        HasVacantSpot = game.HasVacantSpot;
        NumberOfBots = game.NumberOfBots;
        if(game.PlayerOracleIndex>=game.Identities.Count)
            OracleId=Guid.Empty;
        else
            OracleId = game.Identities[game.PlayerOracleIndex].PlayerId;
        OracleRotate = game.OracleRotate;
        Name = game.Name;
        MaxPlayerCount = game.MaxPlayerCount;
        State = game.State;

        CurrentImageId = game.CurrentImageId;
    }

    public static implicit operator GameDto(Game g) => new(g);
}