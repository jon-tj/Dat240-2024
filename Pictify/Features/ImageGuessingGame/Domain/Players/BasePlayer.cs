using Pictify.Features.ImageGuessingGame.Application;
using Pictify.Features.ImageGuessingGame.Application.Events;
using Pictify.Features.ImageGuessingGame.Application.Services;
using Pictify.Features.Players.Application.Services;
using Pictify.SharedKernel;

namespace Pictify.Features.ImageGuessingGame.Domain;

public abstract class BasePlayer : BaseEntity<Guid>
{
    public Guid GameId {get;set;}
    public static int NumberGuessesPerRound = 3;
    public Guid? UserId { get; init; }
    public abstract bool IsHuman { get; }
    public int GuessesLeft { get; set; }

    public IOracleService? OracleService;
    public IPlayerService? PlayerService;
    public string Name { get; protected set; } = "Player";
    private int _score;
    public int Score {
        get=>_score;
        set{
            var oldScore = _score;
            _score = value;
            AddDomainEvent(new PlayerScoreChangedEvent(new PlayerDto(this), oldScore));
        }
    }
    private PlayerState _state;
    public PlayerState State {
        get=>_state;
        set{
            var oldState = _state;
            _state = value;
            AddDomainEvent(new PlayerStateChangedEvent(new PlayerDto(this), oldState));
            if(value==PlayerState.Oracle && OracleService is not null){
                OracleService.OnBecomeOracle(GameId);
            }
        }
    }

    protected BasePlayer(string name, Guid? userId=null, PlayerState state=PlayerState.NotReady)
    {
        Name = name;
        UserId = userId;
        _state = state; // Avoid initial state event
    }
    public BasePlayer(){} // Empty constructor for EF
}