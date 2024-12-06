using FluentResults;
using Pictify.Features.ImageGuessingGame.Application;
using Pictify.Features.ImageGuessingGame.Application.Events;
using Pictify.Features.Players.Application;
using Pictify.SharedKernel;

namespace Pictify.Features.ImageGuessingGame.Domain;

/// <summary>
/// Represents a game in the Image Guessing Game domain.
/// </summary>
/// <remarks>
/// This class encapsulates the core logic and data for a game. It includes properties to track the game's 
/// state, players, images, and rounds, as well as methods to modify the game state and respond to events.
/// Domain events are triggered for key actions like state changes, player interactions, and image selections.
/// </remarks>

public class Game : BaseEntity<Guid> {
    
    public enum GameState{
        Ready,
        InProgress,
        Ended,
        Zombie
    }
    
    public DateTimeOffset CreatedAt { get; init; }
    public int NumberOfBots { get; set; }
    public bool OracleRotate {get; set; } = false;
    public string Name { get; set; } = "";
    public int MaxPlayerCount { get; set; }
    public int NumberOfRoundsToPlay { get; set; } = 1;
    public int CurrentRoundNumber { get; set; } = 1;
    public List<PlayerUserIdentity> Identities { get; protected set; } = [];
    public Guid OraclePlayerId { get; set; } = Guid.Empty;
    
    // The number of bots should not change the player count we're allowed to have :)
    public bool HasVacantSpot => NumberOfPlayers < MaxPlayerCount;
    public int NumberOfPlayers => Identities.Count - NumberOfBots;
    
    private GameState _state = GameState.Ready;
    public GameState State {
        get => _state;
        set {
            if(_state==value) return;
            var oldState = _state;
            _state = value;
            AddDomainEvent(new GameStateChangedEvent(Id, oldState, value));
        }
    }
    public List<Guid> _imageIds {get;set;} = [];
    public Guid CurrentImageId => _imageIds.LastOrDefault();
    public void SelectGameImage(Guid imageId){
        _imageIds.Add(imageId);
        AddDomainEvent(new GameImageSelectedEvent(Id, CurrentImageId));
    }

    private List<Guid> _guessedImagePartIds = [];

    public Game(string name, int maxPlayerCount=8, bool oracleRotate=false, int numberOfRoundsToPlay=1, int numberOfBots=0)
    {
        CreatedAt = DateTimeOffset.Now;
        MaxPlayerCount = maxPlayerCount;
        OracleRotate = oracleRotate;
        Name = name;
        NumberOfRoundsToPlay = numberOfRoundsToPlay;
        NumberOfBots = numberOfBots;
    }
    public Game() {}

    public IEnumerable<Guid> ImageIds => _imageIds.AsReadOnly();

    public void AddGameImage(Guid imageId)
    {
        _imageIds.Add(imageId);
        _guessedImagePartIds = [];

    }
    public void AddImagePart(Guid imagePartId){
        _guessedImagePartIds.Add(imagePartId);
    }
    
    public Result AddPlayer(PlayerDto player)
    {
        if (!HasVacantSpot)
            return Result.Fail("Game is full");
        
        Identities.Add(new PlayerUserIdentity(player));
        AddDomainEvent(new PlayerJoinedGameEvent(Id, player));
        
        return Result.Ok();
    }
    
    public Result RemovePlayer(Guid playerId)
    {
        bool playerFound = false;
        Guid userId = Guid.Empty;
        for(int i=0; i<Identities.Count; i++){
            if(Identities[i].PlayerId == playerId){
                playerFound = true;
                userId = Identities[i].UserId;
                Identities.RemoveAt(i);
                break;
            }
        }

        if(!playerFound)
            return Result.Fail("Player not in game");
        
        if (NumberOfPlayers == 0 && State != GameState.Ended)
            State = GameState.Zombie;

        AddDomainEvent(new PlayerLeftGameEvent(Id, playerId, userId));

        return Result.Ok();
    }

    public void ElectNewOracle(OracleElectionMode electionMode){
        IEnumerable<Guid> candidateOracles;
        switch(electionMode){
            case OracleElectionMode.MustBeBot:
                candidateOracles = Identities.Where(i=>i.PlayerId!=OraclePlayerId && !i.IsHuman).Select(i=>i.PlayerId);
                break;
            default:
                candidateOracles = Identities.Where(i=>i.PlayerId!=OraclePlayerId).Select(i=>i.PlayerId);
                break;
        }

        if(candidateOracles.Count()<=1) return;
        Random r = new();
        OraclePlayerId = candidateOracles.Skip(r.Next(candidateOracles.Count())).First();
    }

    public void StartNextRound(){
        CurrentRoundNumber++;
        if(CurrentRoundNumber>=NumberOfRoundsToPlay){
            CurrentRoundNumber=NumberOfRoundsToPlay;
            State = GameState.Ended; // Notify GameStateChangedEvent
        }else{
            AddDomainEvent(new NextRoundStartedEvent(Id, CurrentRoundNumber));
        }
    }
}