using FluentResults;
using Pictify.Features.ImageGuessingGame.Application.Events;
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
    public List<Guid> PlayerIds { get; protected set; } = new ();
    public int PlayerOracleIndex { get; protected set; } = 0;
    public int NumberOfBots { get; set; }
    public bool OracleRotate {get; set; } = false;
    public string Name { get; set; } = "";
    public int MaxPlayerCount { get; set; }
    private GameState _state = GameState.Ready;
    public GameState State {
        get => _state;
        set {
            _state = value;

        }
    }
    private readonly List<Guid> _imageIds = [];
    public Guid? CurrentImageId => _imageIds.LastOrDefault();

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
    
    public Result AddPlayer(Guid playerId)
    {
        if (State != GameState.Ready)
            return Result.Fail("Cannot join game in current state");

        if (PlayerIds.Count >= MaxPlayerCount)
            return Result.Fail("Game is full");
        
        PlayerIds.Add(playerId);
        AddDomainEvent(new PlayerJoinedGameEvent(Id, playerId));
        
        return Result.Ok();
    }
    
    public Result RemovePlayer(Guid playerId)
    {
        if (!PlayerIds.Contains(playerId))
            return Result.Fail("Player not in game");

        PlayerIds.Remove(playerId);
        AddDomainEvent(new PlayerLeftGameEvent(Id, playerId));

        if (PlayerIds.Count == 0 && State != GameState.Ended)
        {
            State = GameState.Zombie;
        }

        return Result.Ok();
    }
    
}