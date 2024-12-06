using FluentResults;
using Pictify.Features.ImageGuessingGame.Application;
using Pictify.Features.ImageGuessingGame.Application.Events;
using Pictify.Features.Users.Application;
using Pictify.SharedKernel;

namespace Pictify.Features.ImageGuessingGame.Domain;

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
    public int MaxHumanPlayerCount { get; set; }
    public int NumberOfRoundsToPlay { get; set; } = 1;
    public int CurrentRoundNumber { get; set; } = 1;

    private List<BasePlayer> _players { get; set; } = [];

    // Cannot be readonly because errors occur when reading the database.... EF doing some weird stuff.
    public IEnumerable<BasePlayer> Players => _players;//.AsReadOnly();

    public BasePlayer? Oracle{
        get{
            foreach(var p in Players)
                if(p.State == PlayerState.Oracle)
                    return p;
            return null;
        }
    }

    public bool HasVacantSpot => NumberOfHumanPlayers < MaxHumanPlayerCount;
    public int NumberOfHumanPlayers => _players.Count - NumberOfBots;
    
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

    public Game(string name, int maxHumanPlayerCount=8, bool oracleRotate=false, int numberOfRoundsToPlay=1, int numberOfBots=0)
    {
        CreatedAt = DateTimeOffset.Now;
        MaxHumanPlayerCount = maxHumanPlayerCount;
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
    
    public Result AddHumanPlayer(UserDto user)
    {
        if (!HasVacantSpot)
            return Result.Fail("Game is full");
        var player = new Human(user);
        _players.Add(player);
        AddDomainEvent(new PlayerJoinedGameEvent(Id, new PlayerDto(player)));
        return Result.Ok();
    }

    public Result AddBotPlayer(string name = "")
    {
        if(string.IsNullOrWhiteSpace(name)){
            // Select a random name
            var names = new List<string>
            {
                "Alfred", "Ziggy", "RoboTron", "MechaMax", "CircuitSam", 
                "AIlexa", "GearGus", "ByteBea", "NanoNina", "BotBob", 
                "CyberCleo", "DigiDan", "ChipCharlie", "IronIvy", "AutoArlo"
            };
            var random = new Random();
            name = names[random.Next(names.Count)];
        }
        var player = new Bot(name);
        _players.Add(player);
        AddDomainEvent(new PlayerJoinedGameEvent(Id, new PlayerDto(player)));
        return Result.Ok();
    }
    
    public Result RemovePlayer(Guid playerId)
    {
        bool playerFound = false;
        Guid? userId = Guid.Empty;
        for(int i=0; i<_players.Count; i++){
            if(_players[i].Id == playerId){
                playerFound = true;
                userId = _players[i].UserId;
                _players.RemoveAt(i);
                break;
            }
        }

        if(!playerFound)
            return Result.Fail("Player not in game");
        
        if (NumberOfHumanPlayers == 0 && State != GameState.Ended)
            State = GameState.Zombie;

        AddDomainEvent(new PlayerLeftGameEvent(Id, playerId, userId));
        return Result.Ok();
    }

<<<<<<< HEAD
    public void ElectNewOracle(OracleElectionMode electionMode){
        IEnumerable<Guid> candidateOracles = electionMode switch
        {
            OracleElectionMode.MustBeBot => Identities.Where(i => i.PlayerId != OraclePlayerId && !i.IsHuman).Select(i => i.PlayerId),
            _ => Identities.Where(i => i.PlayerId != OraclePlayerId).Select(i => i.PlayerId),
        };
=======
    public Result<Guid> ElectNewOracle(OracleElectionMode electionMode){
        Guid checkOracleId = Oracle is null? Guid.NewGuid() : Oracle.Id;
        IEnumerable<BasePlayer> candidateOracles = _players.Where(i=>i.Id!=checkOracleId);
        switch(electionMode){
            case OracleElectionMode.MustBeBot:
                candidateOracles = candidateOracles.Where(i=>!i.IsHuman);
                break;
            case OracleElectionMode.PreferBot:
                candidateOracles = _players;
                var playerIdentities = candidateOracles.Where(i=>i.IsHuman);
                var botIdentities = candidateOracles.Where(i=>!i.IsHuman);
                var samples = playerIdentities.ToList();
                for (int i = 0; i < 40; i++)
                    samples.AddRange(botIdentities);
                candidateOracles = samples;
                break;
            default:
                candidateOracles = _players;
                break;
        }
>>>>>>> f2a3b42 (Players into game domain)

        if(candidateOracles.Count()==0) return Result.Fail("No candidate oracles found.");
        Random r = new();
        var randomIdx = r.Next(candidateOracles.Count());
        candidateOracles.Skip(randomIdx).First().State = PlayerState.Oracle;
        return Result.Ok(Oracle!.Id);
    }

    public void StartNextRound(){
        CurrentRoundNumber++;
        if(CurrentRoundNumber>=NumberOfRoundsToPlay){
            // Game is complete
            CurrentRoundNumber=NumberOfRoundsToPlay;
            State = GameState.Ended;
        }else{
            // Reset the number of guesses and notify next round started.
            foreach(var p in _players)
                p.GuessesLeft = BasePlayer.NumberGuessesPerRound;
            AddDomainEvent(new NextRoundStartedEvent(Id, CurrentRoundNumber));
        }
    }
}