using Pictify.Features.Players.Application;
using Pictify.Features.Players.Application.Events;
using Pictify.Features.Players.Application.Services;
using Pictify.SharedKernel;

namespace Pictify.Features.Players.Domain;

/// <summary>
/// Represents a base player in the game, holding the common properties and methods for all players (human and bots).
/// </summary>
public enum PlayerState{
    NotReady,
    Ready,
    Guessing,
    Oracle,
    Spectating,
    Left
}

public abstract class BasePlayer : BaseEntity<Guid>
{
    public static int NumberGuessesPerRound = 3;
    public Guid GameId { get; init; }

    public Guid? UserId { get; init; }
    public bool IsHuman => UserId is not null;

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
                OracleService.OnBecomeOracle(GameId, Id);
            }
        }
    }

    protected BasePlayer(string name, Guid gameId, Guid? userId=null, PlayerState state=PlayerState.NotReady)
    {
        Name = name;
        GameId = gameId;
        UserId = userId;
        _state = state; // Avoid initial state event
    }
}