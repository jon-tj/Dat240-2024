using FluentResults;
using Pictify.Features.Players.Domain;
using Pictify.Features.Users.Application;
using Pictify.Features.Players.Data;
using MediatR;

namespace Pictify.Features.Players.Application.Services;

/// <summary>
/// Factory service for creating players in the game, including human players and bots.
/// Implements the <see cref="IPlayerFactory"/> interface.
/// </summary>
/// <remarks>
/// This service handles the creation of both human and bot players, ensuring they are properly initialized
/// and saved in the database. The bot players are also equipped with oracle capabilities through the 
/// <see cref="BotOracleService"/>.
/// </remarks>
public class PlayerFactory : IPlayerFactory
{
    private readonly PlayerContext _dbContext;

    public PlayerFactory(PlayerContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<Result<PlayerDto>> CreateHumanPlayer(UserDto user, Guid gameId)
    {
        
        if (user == null)
            return Result.Fail<PlayerDto>("User cannot be null");

        if (gameId == Guid.Empty)
            return Result.Fail<PlayerDto>("Game ID cannot be empty");
        
        var player = new Human(user, gameId);
        if (_dbContext.Players == null)
            return Result.Fail<PlayerDto>("Players DbSet cannot be null");

        await _dbContext.Players.AddAsync(player);
        await _dbContext.SaveChangesAsync();
        return Result.Ok(new PlayerDto(player));
    }

    public async Task<Result<PlayerDto>> CreateBotPlayer(Guid gameId, IMediator mediator)
    {
        if (gameId == Guid.Empty)
            return Result.Fail<PlayerDto>("Game ID cannot be empty");

        var player = new Bot(gameId,"🤖 "+CreateRandomName());
        player.OracleService = new BotOracleService(mediator);

        if (_dbContext.Players == null)
            return Result.Fail<PlayerDto>("Players DbSet cannot be null");
        await _dbContext.Players.AddAsync(player);
        await _dbContext.SaveChangesAsync();
        return Result.Ok(new PlayerDto(player));
    }

    string CreateRandomName(){
        Random r = new Random();
        string[] names = { "Alfred", "Sparky", "Byte", "Robo", "Zippy", "Nova", "Echo", "Bolt", "Atom", "Circuit" };
        return names[r.Next(names.Length)];
    }
}
