using FluentResults;
using Pictify.Features.ImageGuessingGame.Application.Events;
using Pictify.Features.Players.Application;
using Pictify.SharedKernel;

namespace Pictify.Features.ImageGuessingGame.Domain;


public class Game : BaseEntity<Guid> {
    
    public enum GameState{
        Ready,
        InProgress,
        Ended,
        Zombie
    }
    public int CurrentRoundNumber { get; set; } = 1;
    public int NumberOfRoundsToPlay { get; set; } = 1;
    public List<PlayerUserIdentity> Identities { get; protected set; } = new ();
    public int PlayerOracleIndex { get; protected set; } = 0;
    public int NumberOfBots { get; set; }
    public bool OracleRotate {get; set; } = false;
    public string Name { get; set; } = "";
    public int MaxPlayerCount { get; set; }
    
    // The number of bots should not change the player count we're allowed to have :)
    public bool HasVacantSpot => Identities.Count - NumberOfBots < MaxPlayerCount;
    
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
    private readonly List<Guid> _imageIds = [];
    public Guid CurrentImageId => _imageIds.LastOrDefault();

    private List<Guid> _guessedImagePartIds = [];

    public Game(string name, int maxPlayerCount=8, bool oracleRotate=false, int numberOfRoundsToPlay=1)
    {
        MaxPlayerCount = maxPlayerCount;
        OracleRotate = oracleRotate;
        Name = name;
        NumberOfRoundsToPlay = numberOfRoundsToPlay;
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

    public bool ContainsUser(Guid userId){
        foreach(var identity in Identities)
            if(identity.UserId == userId) return true;
        return false;
    }

    public bool ContainsPlayer(Guid playerId){
        foreach(var identity in Identities)
            if(identity.PlayerId == playerId) return true;
        return false;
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
        
        if (Identities.Count == 0 && State != GameState.Ended)
            State = GameState.Zombie;

        AddDomainEvent(new PlayerLeftGameEvent(Id, playerId, userId));

        return Result.Ok();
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