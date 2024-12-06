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
    public PlayerDto[] Players { get; init; } = [];
    public int NumberOfBots {get; set;}
    public int NumberOfHumanPlayers => Players.Length - NumberOfBots;

    public Guid? OracleId { get; init; }
    public string Name {get; init;} = "";
    public int MaxHumanPlayerCount { get; init; }
    public Game.GameState State { get; set; }
    public Guid CurrentImageId;
    public bool HasVacantSpot;
    public GameDto(){}
    public GameDto(Game game){
        CurrentRoundNumber = game.CurrentRoundNumber;
        NumberOfRoundsToPlay = game.NumberOfRoundsToPlay;
        Id = game.Id;
        Players = game.Players.Select(i=>new PlayerDto(i)).ToArray();
        HasVacantSpot = game.HasVacantSpot;
        NumberOfBots = game.NumberOfBots;
        OracleId = game.Oracle?.Id;
        OracleRotate = game.OracleRotate;
        Name = game.Name;
        MaxHumanPlayerCount = game.MaxHumanPlayerCount;
        State = game.State;

        CurrentImageId = game.CurrentImageId;
    }

    public static implicit operator GameDto(Game g) => new(g);
}