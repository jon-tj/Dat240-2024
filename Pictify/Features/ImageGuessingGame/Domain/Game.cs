using Pictify.Features.ImageGuessingGame.Domain.Players;
using Pictify.SharedKernel;

namespace Pictify.Features.ImageGuessingGame.Domain;

public class Game : BaseEntity<Guid> {
    
    public enum GameState{
        Ready,
        InProgress,
        Ended,
        Zombie
    }
    public int CurrentRoundNumber { get; set; }
    public List<Guid> PlayerIds { get; protected set; } = new ();
    public string Name {get; set;} = "";
    public int MaxPlayerCount { get; set; }
    private GameState _state = GameState.Ready;
    public GameState State {
        get => _state;
        set {
            _state = value;

        }
    }
    public bool HasVacantSpot(){
        return PlayerIds.Count < MaxPlayerCount;
    }

    private readonly List<Guid> _imageIds = [];
    public Guid CurrentImageId => _imageIds.Last();

    private List<int> _guessedImagePartIds = [];

    public Game(int maxPlayerCount=8)
    {
        MaxPlayerCount = maxPlayerCount;
    }
    public Game() : base(){}

    public IEnumerable<Guid> ImageIds => _imageIds.AsReadOnly();

    public void AddGameImage(Guid imageId)
    {
        _imageIds.Add(imageId);
        _guessedImagePartIds = [];

    }
    public void AddImagePart(int imagePartId){
        _guessedImagePartIds.Add(imagePartId);
    }
}