using FluentResults;
using MediatR;
using Pictify.Features.ImageGuessingGame.Data;
using Pictify.Features.Players.Application.Services;
using Pictify.Features.Users.Application;

namespace Pictify.Features.ImageGuessingGame.Application;

public class AddUserToGame {
    public record Request(Guid GameId, UserDto User) : IRequest<Result>;
    public class Handler(GameContext db, IPlayerFactory playerFactory) : IRequestHandler<Request, Result> {
        private readonly GameContext _db = db ?? throw new ArgumentNullException(nameof(db));
        private readonly IPlayerFactory _playerFactory = playerFactory ?? throw new ArgumentNullException(nameof(playerFactory));
        public async Task<Result> Handle(Request request, CancellationToken cancellationToken)
        {
            if (_db.Games == null)
                return Result.Fail("Games collection is null");

            var game = await _db.Games
                .FindAsync(new object[] { request.GameId }, cancellationToken);

            if (game is null)
                return Result.Fail($"Could not find game {request.GameId}");

            if(game.ContainsUser(request.User.Id)) return Result.Ok();
                
            var playerResult = await _playerFactory.CreateHumanPlayer(request.User, game.Id);
            if (playerResult.IsFailed)
                return Result.Fail(playerResult.Errors);

            var result = game.AddPlayer(playerResult.Value);
            if (result.IsFailed) 
                return result;

            await _db.SaveChangesAsync(cancellationToken);
            return Result.Ok();
        }
    }
}
