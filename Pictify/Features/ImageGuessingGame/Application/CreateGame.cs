using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.ImageGuessingGame.Data;
using Pictify.Features.ImageGuessingGame.Domain;
using Pictify.Features.Players.Application.Services;

namespace Pictify.Features.ImageGuessingGame.Application;



/// <summary>
/// Handles the creation of a new game with the specified parameters.
/// </summary>
/// <remarks>
/// This class defines the request and handler for creating a new game in the Image Guessing Game feature. 
/// The handler generates a unique game name, initializes the game with players (including optional bot players), 
/// and elects an oracle for the game. The game is then saved to the database.
/// </remarks>
public class CreateGame {
    public record Request(
        string Name,
        int MaxPlayerCount=8,
        bool OracleRotate=false,
        int NumberOfRoundsToPlay=1,
        int NumberOfBots=0
    ) : IRequest<Result<GameDto>>;
    public class Handler(GameContext db, IPlayerFactory playerFactory, IMediator mediator) : IRequestHandler<Request, Result<GameDto>> {
        private readonly GameContext _db = db ?? throw new ArgumentNullException(nameof(db));
        private readonly IMediator _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        private readonly IPlayerFactory _playerFactory = playerFactory ?? throw new ArgumentNullException(nameof(playerFactory));
        public async Task<Result<GameDto>> Handle(Request request, CancellationToken cancellationToken)
        {
            var uniqueName = await GenerateUniqueName(request.Name, cancellationToken);
            var game = new Game(
                uniqueName,
                request.MaxPlayerCount,
                request.OracleRotate,
                request.NumberOfRoundsToPlay,
                request.NumberOfBots
            ){Id=Guid.NewGuid()};

            if (_db.Games == null)
                throw new InvalidOperationException("Games DbSet is null.");

            // Add the bots to the player list as specified
            for (int i = 0; i < game.NumberOfBots; i++)
            {
                var playerResult = await _playerFactory.CreateBotPlayer(game.Id, _mediator);
                if (playerResult.IsFailed)
                    return Result.Fail(playerResult.Errors);

                var addResult = game.AddPlayer(playerResult.Value);
                if (addResult.IsFailed)
                    return addResult;
            }

            game.ElectNewOracle(game.NumberOfBots>0? OracleElectionMode.MustBeBot:OracleElectionMode.AnyPlayer);

            // Save the game
            _db.Games.Add(game);
            await _db.SaveChangesAsync(cancellationToken);

            return Result.Ok(new GameDto(game));
        }

        private async Task<string> GenerateUniqueName(string baseName, CancellationToken cancellationToken)
        {
            if (!await _db.Games.AnyAsync(g => g.Name == baseName, cancellationToken))
            {
                return baseName;
            }

            var existingNames = await _db.Games
                .Where(g => g.Name.StartsWith(baseName))
                .Select(g => g.Name)
                .ToListAsync(cancellationToken);

            var suffixes = existingNames
                .Select(name => name[baseName.Length..])
                .Select(suffix => int.TryParse(suffix, out var num) ? num : 0)
                .DefaultIfEmpty(0)
                .Max();

            return $"{baseName}{suffixes + 1}";
        }
    }
}
