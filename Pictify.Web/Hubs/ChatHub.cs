using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Pictify.Features.ImageGuessingGame.Application;
using Pictify.Features.Images.Application;
using Pictify.Features.Images.Application.Services;
using Pictify.Features.Players.Application;
using Pictify.Features.Players.Application.Services;
using Pictify.Features.Players.Domain;

namespace Pictify.Web.Hubs;

/// <summary>
/// A SignalR Hub for managing real-time communication between clients in the game.
/// This hub facilitates game interactions, including player joining, leaving, state changes, and message sending.
/// </summary>
/// <remarks>
/// The <see cref="ChatHub"/> class handles all client-server communication related to game events, including player actions,
/// image selection, guesses, and status updates. It uses SignalR for broadcasting events to clients and MediatR for interacting
/// with application services.
/// </remarks>
public class ChatHub(IMediator mediator, ILogger<ChatHub> logger) : Hub 
{
    string UserName => Context.User!.FindFirst(ClaimTypes.Name)?.Value!;
    Guid UserId => new Guid(Context.User!.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
    
    [Authorize]
    public async void PlayerJoin(string gameId){
        var pl = await mediator.Send(new GetPlayerByUserId.Request(UserId));
        if(pl.IsFailed)
            return;
            
        var audience = Clients.AllExcept([Context.ConnectionId]);
        await audience.SendAsync("PlayerJoin", pl.Value);
        Console.WriteLine($"User {UserName} is connecting to game '{gameId}'!");
    }
    
    [Authorize]
    public async void PlayerLeave(string gameId, string playerId){
        Guid playerGuid = new Guid(playerId);
        string username = Context.User!.FindFirst(ClaimTypes.Name)?.Value!;
        try{
            Guid gameIdGuid = new Guid(gameId);
            var remPlayerResult = await mediator.Send(new RemovePlayerFromGame.Request(gameIdGuid, playerGuid));
            if(!remPlayerResult.IsSuccess){
                Console.WriteLine("Game not found or player not in game!");
                return;
            }
        }catch(Exception){
            Console.WriteLine("Invalid Guid passed to PlayerJoin method in Hub");
        }
        Console.WriteLine($"User {username} left game '{gameId}'!");
        
        await Clients.All.SendAsync("PlayerLeave", username, playerId, gameId);
    }
    
    public async void GetPlayerList(string gameId){
        try{
            var pl = await mediator.Send(new GetPlayersByGameId.Request(new Guid(gameId)));
            if(pl.IsSuccess)
                await Clients.Caller.SendAsync("ReceivePlayerList", pl.Value);
        }catch(Exception){
            Console.WriteLine("Invalid Guid passed to PlayerJoin method in Hub");
        }
    }

    public async Task RequestChangePlayerState(int state)
    {
        var pl = await mediator.Send(new GetPlayerByUserId.Request(UserId));
        if(pl.IsFailed)
            return;

        Guid playerId = pl.Value.Id;
        
        var result = await mediator.Send(new ChangePlayerState.Request(playerId, (PlayerState)state));

        if (result.IsFailed)
        {
            logger.LogWarning($"Failed to update player state: {result.Errors[0].Message}");
            return;
        }

        await Clients.All.SendAsync("PlayerStateChanged", playerId, state);

        var pls = await mediator.Send(new GetPlayersByGameId.Request(pl.Value.GameId));
        if(pls.IsFailed)
            return;
            
        var game = await mediator.Send(new GetGameById.Request(pl.Value.GameId));
        if(game.IsFailed)
            return;

        // TODO: oracle election mode should not be hard coded as MustBeBot.
        var oracle = await mediator.Send(new ElectNewOracle.Request(game.Value.Id, OracleElectionMode.MustBeBot));
        if(oracle.IsFailed)
            return;

        if(pls.Value.All(p=>p.State == PlayerState.Ready)){
            await Clients.All.SendAsync("PlayerStateChanged", oracle.Value, PlayerState.Oracle);
        }
        Console.WriteLine("NEW ORACLE"+oracle.Value);
        if(oracle.Value == Guid.Empty){
            // If the new oracle is a bot, just fast forward the process. Automatically select an image
            var oracleService = new BotOracleService(mediator);
            var imageId = await oracleService.SelectGameImage();
            var setRes = await mediator.Send(new SelectGameImage.Request(game.Value.Id,imageId));
            await ImagePartClicked(imageId.ToString(), [(await oracleService.SelectImagePart(imageId)).ToString()]);
            await SendStatusMessage(false, "Oracle revealed an image part! Guess away!");
        }
    }

    public async Task SendMessage(string message)
    {
        // Sending a message is the same as guessing.
        var playerResult = await mediator.Send(new GetPlayerByUserId.Request(UserId));
        if (playerResult.IsFailed || playerResult.Value is null)
        {
            Console.WriteLine($"Player for user {UserId} not found");
            await Clients.All.SendAsync("ReceiveMessage", UserName, message);
            return;
        }

        var player = playerResult.Value;
        var gameResult = await mediator.Send(new GetGameById.Request(player.GameId));
        if (gameResult.IsFailed)
        {
            Console.WriteLine($"Could not find game {player.GameId}");
            await Clients.All.SendAsync("ReceiveMessage", UserName, message);
            return;
        }

        var game = gameResult.Value;
        if (game.CurrentImageId == Guid.Empty)
        {
            await Clients.All.SendAsync("ReceiveMessage", UserName, message);
            return;
        }

        var imageResult = await mediator.Send(new GetImageById.Request(game.CurrentImageId));
        if (imageResult.IsFailed)
        {
            Console.WriteLine($"Could not find image {game.CurrentImageId}");
            await Clients.All.SendAsync("ReceiveMessage", UserName, message);
            return;
        }

        var image = imageResult.Value;
        bool guessWasCorrect = image.Label == message;
        var guessResult = await mediator.Send(new PlayerMakeGuess.Request(player.Id, guessWasCorrect));
        int guessesLeft = guessResult.IsSuccess ? guessResult.Value : 0;

        if (guessWasCorrect)
        {
            await Clients.All.SendAsync("GuessCorrect", player);
            await GetAllImageParts(game.CurrentImageId.ToString());
        }

        // If a bot is the current oracle, reveal a new part when message is sent
        if (game.OracleId == Guid.Empty)
        {
            var oracleService = new BotOracleService(mediator);
            var imageId = game.CurrentImageId;
            var selectedPart = await oracleService.SelectImagePart(imageId);
            await ImagePartClicked(imageId.ToString(), [selectedPart.ToString()]);

            Console.WriteLine("GUESSES " + guessesLeft);

            if (guessesLeft <= 0)
            {
                await GetAllImageParts(game.CurrentImageId.ToString(), false);
            }
        }

        // Send out message in chat
        await Clients.All.SendAsync("ReceiveMessage", UserName, message);
    }

    public async Task SendStatusMessage(bool ignoreCaller, string message)
    {
        IClientProxy audience;
        if(ignoreCaller)
            audience = Clients.AllExcept([Context.ConnectionId]);
        else
            audience = Clients.All;
        await audience.SendAsync("ReceiveStatusMessage", message);
    }
    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userGuid = new Guid(Context.User!.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
        await Clients.All.SendAsync("PlayerLeave-------", userGuid); // Not in use :))
    }

    public async Task GetAllImageParts(string imageId, bool callerOnly=true)
    {
        Console.WriteLine($"GetAllImageParts called with imageFolder: {imageId}");
        var result = await mediator.Send(new GetFragmentIds.Request(Guid.Parse(imageId)));
        if (!result.IsSuccess)
        {
            Console.WriteLine($"Could not find image with ID {imageId}");
            return;
        }
        var audience = callerOnly? Clients.Caller : Clients.All;
        await audience.SendAsync("ReceiveAllParts", imageId, result.Value);
    }

    public async Task ImagePartClicked(string imageId, List<string> partIds)
    {
        Console.WriteLine($"ImagePartClicked called with partIds: {imageId}, {string.Join(", ", partIds)}");

        // Parse partIds to a list of Guids
        var parsedPartIds = partIds
            .Select(id => Guid.TryParse(id, out var guid) ? guid : (Guid?)null)
            .Where(guid => guid.HasValue)
            .Select(guid => guid!.Value)
            .ToList();

        if (parsedPartIds.Count == 0)
        {
            Console.WriteLine("No valid partIds were provided.");
            return;
        }

        // Send the request to the mediator
        var result = await mediator.Send(new GetFragmentIds.Request(Guid.Parse(imageId), parsedPartIds));

        if (!result.IsSuccess)
        {
            Console.WriteLine($"Could not find image or parts with provided IDs. ImageId: {imageId}");
            return;
        }

        // Notify clients with the result
        await Clients.All.SendAsync("ReceiveSomeParts", imageId, result.Value);
    }
    
    public async Task ImageClicked(string imageId)
    {
        // Essentially the same as GetAllImageParts but we send to all clients instead
        Console.WriteLine($"GetAllImageParts called with imageFolder: {imageId}");
        var result = await mediator.Send(new GetFragmentIds.Request(Guid.Parse(imageId)));
        if (!result.IsSuccess)
        {
            Console.WriteLine($"Could not find image with ID {imageId}");
            return;
        }
        
        await Clients.Caller.SendAsync("ReceiveAllParts", imageId, result.Value);
    }

    public async Task StartNextRound(string gameId){
        var res = await mediator.Send(new StartNextRound.Request(new Guid(gameId)));
        if(res.IsFailed){
            Console.WriteLine($"Could not start round for game not found: {gameId}");
        }

        await Clients.All.SendAsync("NextRoundStarted", res.Value.CurrentRoundNumber);
        await Clients.All.SendAsync("ReceiveStatusMessage", "New round started!");
    }
}

