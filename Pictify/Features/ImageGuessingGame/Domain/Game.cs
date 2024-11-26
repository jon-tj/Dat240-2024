using Pictify.Features.ImageGuessingGame.Domain.Players;
using Pictify.SharedKernel;

namespace Pictify.Features.ImageGuessingGame.Domain;

public class Game : BaseEntity<Guid> {
    
    public enum Status{
        InProgress,
        Ended,
        Zombie
    }
    public int CurrentRound {get; set; }
    public List<BasePlayer> Players { get; protected set; } = new ();
    internal Status status;

    private readonly List<Guid> _imageIds = [];
    public Guid CurrentImageId => _imageIds.Last();

    private List<int> _guessedImagePartIds = [];

    public IEnumerable<Guid> ImageIds => _imageIds.AsReadOnly();

    public void AddGameImage(Guid imageId)
    {
        _imageIds.Add(imageId);
        _guessedImagePartIds = [];

    }
    public void AddImagePart(int imagePartId){
        _guessedImagePartIds.Add(imagePartId);
    }

    public void End(){
        status = Status.Ended;

    }
}