using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.ImageGuessingGame.Data;
using Pictify.Features.ImageGuessingGame.Domain;
using Pictify.Features.Players.Application.Services;
using Pictify.Features.Users.Application;

namespace Pictify.Features.ImageGuessingGame.Application;

/// <summary>
/// Create a new player for the given user inside a game.
/// </summary>
public class AddUserToGame {
    public record Request(Guid GameId, UserDto User) : IRequest<Result>;
    public class Handler(GameContext db, IPlayerFactory playerFactory) : IRequestHandler<Request, Result> {
        private readonly GameContext _db = db ?? throw new ArgumentNullException(nameof(db));
        private readonly IPlayerFactory _playerFactory = playerFactory ?? throw new ArgumentNullException(nameof(playerFactory));
        public async Task<Result> Handle(Request request, CancellationToken cancellationToken)
        {
            if (_db.Games == null)
                return Result.Fail("Games collection is null");

            // Attempt to find the specified game in the database
            var game = await _db.Games
                .FindAsync([request.GameId], cancellationToken);

            if (game is null)
                return Result.Fail($"Could not find game {request.GameId}");

            if (game.Identities.Any(i => i.UserId == request.User.Id))
                return Result.Ok();
            
            return await AddPlayerToGame(game, request.User, cancellationToken);
        }
        
        private async Task<Result> AddPlayerToGame(Game game, UserDto user, CancellationToken cancellationToken)
        {
            var playerResult = await _playerFactory.CreateHumanPlayer(user, game.Id);
            if (playerResult.IsFailed)
                return Result.Fail(playerResult.Errors);

            var addResult = game.AddPlayer(playerResult.Value);
            if (addResult.IsFailed)
                return addResult;

            // Save the changes to the database
            await _db.SaveChangesAsync(cancellationToken);
            return Result.Ok();
        }
    }
    
    
}