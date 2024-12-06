using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.ImageGuessingGame.Data;
using Pictify.Features.ImageGuessingGame.Domain;
using Pictify.Features.Users.Application;

namespace Pictify.Features.ImageGuessingGame.Application;

/// <summary>
/// Create a new player for the given user inside a game.
/// </summary>
public class AddUserToGame {
    public record Request(Guid GameId, UserDto User) : IRequest<Result>;
    public class Handler(GameContext db) : IRequestHandler<Request, Result> {
        private readonly GameContext _db = db ?? throw new ArgumentNullException(nameof(db));
        public async Task<Result> Handle(Request request, CancellationToken cancellationToken)
        {
            Console.WriteLine("ADD user to game");
            var game = await _db.Games
                .Include(g => g.Players)
                .SingleOrDefaultAsync(g => g.Id == request.GameId, cancellationToken);
            Console.WriteLine("1-----------");
            if (game is null)
                return Result.Fail($"Could not find game {request.GameId}");

            Console.WriteLine("2-----------");
            if (game.Players.Any(p => p.UserId == request.User.Id))
                return Result.Ok();

            Console.WriteLine("3-----------");
            game.AddHumanPlayer(request.User);
            await _db.SaveChangesAsync(cancellationToken);
            Console.WriteLine("4-----------");

            return Result.Ok();
        }
    }
    
    
}