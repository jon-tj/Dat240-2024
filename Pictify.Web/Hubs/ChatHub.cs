using System.Security.Claims;
using FluentResults;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Pictify.Features.ImageGuessingGame.Application;
using Pictify.Features.ImageGuessingGame.Application.Services;
using Pictify.Features.Images.Application;
using Pictify.Features.Images.Application.Services;
using Pictify.Features.Players.Application;

namespace Pictify.Web.Hubs;

/// <summary>
/// A SignalR Hub for managing real-time communication between clients in the game.
/// This hub facilitates game interactions, including player joining, leaving, state changes, and message sending.
/// </summary>
/// <remarks>
/// The <see cref="ChatHub"/> class handles all client-server communication related to game events, including player actions,
/// image selection, guesses, and status updates. It uses SignalR for broadcasting events to clients and MediatR for interacting
/// with application services.
/// 
/// Available functions:
/// <list type="bullet">
///     <item> PlayerJoin() -> PlayerDto newPlayer, PlayerDto[] playersInGame </item>
///     <item> PlayerLeave() -> PlayerDto </item>
///     <item> GetPlayers() -> PlayerDto[] </item>
///     <item> ChangePlayerState(state) -> PlayerDto </item>
///     <item> SendMessage(message) -> MessageDto </item>
///     <item> SendStatusMessage(message) -> MessageDto </item>
///     <item> GetAllImageParts(imageId) -> imagePartId[] </item>
///     <item> RevealImagePart(imageId, imagePartId) -> imagePartId </item>
///     <item> StartNextRound() -> MessageDto </item>
/// </list>
/// </remarks>
[Authorize]
public class ChatHub(IMediator mediator, ILogger<ChatHub> logger) : Hub 
{
    string UserName => Context.User!.FindFirst(ClaimTypes.Name)?.Value!;
    Guid UserId => new Guid(Context.User!.FindFirst(ClaimTypes.NameIdentifier)?.Value!);

    public async Task<Result<PlayerDto>> GetPlayer(){
        var pl = await mediator.Send(new GetPlayerByUserId.Request(UserId));
        if(pl.IsSuccess)
            return Result.Ok(pl.Value);
        logger.LogError($"Failed to find player for UserId {UserId}!");
        return Result.Fail("Player not found");
    }
    
    /// <summary>
    /// Notifies all players in the game when a new player joins.
    /// </summary>
    /// <returns>
    /// Sends the following data to all clients:
    /// <list type="bullet">
    ///     <item> The new player as a PlayerDto. </item>
    ///     <item> The players as PlayerDto's in the game. </item>
    /// </list>
    /// </returns>
    public async void PlayerJoin()
    {
        var player = await GetPlayer();
        if (player.IsFailed) return;
        
        await Clients.All.SendAsync("PlayerJoined", player);
        GetPlayers();
        logger.LogInformation($"User {UserName} connected to game!");
    }
    
    /// <summary>
    /// Caller leaves the game and notifies players in the game.
    /// </summary>
    /// <sends> Caller as a PlayerDto. </sends>
    public async void PlayerLeave(){
        var player = await GetPlayer();
        if(player.IsFailed) return;
        var remPlayerResult = await mediator.Send(new RemovePlayerFromGame.Request(player.Value.GameId,player.Value.Id));
        if(!remPlayerResult.IsSuccess){
            logger.LogError("Failed to remove user from game: "+remPlayerResult.Reasons.First().Message);
            return;
        }
        
        await Clients.All.SendAsync("PlayerLeft", player);
        logger.LogInformation($"User {UserName} left game!");
    }
    
    /// <summary>
    /// Request a list of players in the same game as the caller.
    /// </summary>
    /// <returns> The players as PlayerDto's in the game. </returns>
    public async void GetPlayers(){
        var player = await GetPlayer();
        if(player.IsFailed) return;
        var pl = await mediator.Send(new GetGameById.Request(player.Value.GameId));
        if(pl.IsSuccess)
            await Clients.Caller.SendAsync("GetPlayerList", pl.Value.Players);
    }

    /// <summary>
    /// Update the state of the caller.
    /// </summary>
    /// <sends> Caller as a PlayerDto. </sends>
    public async Task SetPlayerState(int state)
    {
        // Get the player requesting state change
        var pl = await mediator.Send(new GetPlayerByUserId.Request(UserId));
        if(pl.IsFailed)
            return;

        var result = await mediator.Send(new ChangePlayerState.Request(pl.Value.Id, (PlayerState)state));
        if (result.IsFailed)
        {
            logger.LogWarning($"Failed to update player state: "+result.Reasons.First().Message);
            return;
        }
        pl.Value.State = (PlayerState)state;

        await Clients.All.SendAsync("PlayerStateChanged", pl.Value);

        // Check if all players have entered the ready state
        var pls = await mediator.Send(new GetGameById.Request(pl.Value.GameId));
        if(pls.IsFailed)
            return;
            
        var game = await mediator.Send(new GetGameById.Request(pl.Value.GameId));
        if(game.IsFailed)
            return;

        if(pls.Value.Players.All(p=>p.State == PlayerState.Ready)){
            // Elect a new oracle and notify all clients.    
            // TODO: oracle election mode should not be hard-coded.
            var oracle = await mediator.Send(new ElectNewOracle.Request(game.Value.Id, OracleElectionMode.PreferBot));
            if(oracle.IsFailed)
                return;
                
            var setState = await mediator.Send(new ChangePlayerState.Request(oracle.Value, PlayerState.Oracle));
            if(setState.IsFailed)
                return;

            logger.LogInformation("New oracle elected: "+oracle.Value);
            
            // If the new oracle is a bot, just fast forward the process. Automatically select an image.
            if(oracle.Value == Guid.Empty){
                var oracleService = new BotOracleService(mediator);
                var imageId = await oracleService.SelectGameImage();
                var setRes = await mediator.Send(new SelectGameImage.Request(game.Value.Id,imageId));
                await RevealImagePart(imageId.ToString(), (await oracleService.SelectImagePart(imageId)).ToString());
                await SendStatusMessage(false, "Oracle revealed an image part! Guess away!");
            }
            
            await Clients.All.SendAsync("PlayerStateChanged", oracle.Value, PlayerState.Oracle);
        }
    }

    public async Task SendMessage(string message)
    {
        // Sending a message is the same as guessing.
        var pl = await mediator.Send(new GetPlayerByUserId.Request(UserId));
        if(pl.IsFailed){
            logger.LogError($"Player for user {UserId} not found");
        }else{
            
            var game = await mediator.Send(new GetGameById.Request(pl.Value.GameId));
            if(game.IsFailed){
                logger.LogError($"Could not find game {pl.Value.GameId}");
            }else{
                // Cannot guess the label if the image has not been chosen
                if(game.Value.CurrentImageId != Guid.Empty){
                    var img = await mediator.Send(new GetImageById.Request(game.Value.CurrentImageId));
                    int guessesLeft = 0;
                    if(img.IsFailed){
                        logger.LogError($"Could not find image {game.Value.CurrentImageId}");
                    }else{
                        bool guessWasCorrect = img.Value.Label == message;
                        var guessRes = await mediator.Send(new PlayerMakeGuess.Request(pl.Value.Id, guessWasCorrect));
                        if(guessRes.IsSuccess)
                            guessesLeft = guessRes.Value;
                        if(guessWasCorrect){
                            await Clients.All.SendAsync("GuessCorrect", pl);
                            // Reveal the image for all players
                            await GetAllImageParts(game.Value.CurrentImageId.ToString());
                        }
                    }
                    // If a bot is the current oracle, reveal a new part when message is sent
                    if(game.Value.OracleId == Guid.Empty){
                        var oracleService = new BotOracleService(mediator);
                        var imageId = game.Value.CurrentImageId;
                        await RevealImagePart(imageId.ToString(), (await oracleService.SelectImagePart(imageId)).ToString());
                        if(guessesLeft<=0){
                            // Reveal the image for all players
                            await GetAllImageParts(game.Value.CurrentImageId.ToString(), false);
                        }
                    }
                }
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

    public async Task GetAllImageParts(string imageId, bool callerOnly=true)
    {
        var result = await mediator.Send(new GetImagePartIds.Request(Guid.Parse(imageId)));
        if (!result.IsSuccess)
        {
            logger.LogError($"Could not find image with ID {imageId}");
            return;
        }
        var audience = callerOnly? Clients.Caller : Clients.All;
        await audience.SendAsync("ReceiveAllParts", imageId, result.Value);
    }

    public async Task RevealImagePart(string imageId, string partId, bool notifyCaller=false)
    {
        Guid partGuid;
        if(!Guid.TryParse(partId, out partGuid)){
            logger.LogError("Could not parse partId on RevealImagePart.");
            return;
        }
        
        // Get the game we are currently in
        var pl = await mediator.Send(new GetPlayerByUserId.Request(UserId));
        if(pl.IsFailed)
            logger.LogError($"Player for user {UserId} not found");

        // Store the selected image part in database so new players can come and retrieve later.
        var result = await mediator.Send(new SelectGameImagePart.Request(pl.Value.GameId, partGuid));

        if (!result.IsSuccess)
        {
            logger.LogError("Failed to select game image part! Reason: "+result.Reasons.First().Message);
            return;
        }

        var audience = notifyCaller? Clients.All : Clients.AllExcept([Context.ConnectionId]);
        await audience.SendAsync("ReceiveSomeParts", imageId, partId);
    }

    public async Task StartNextRound(string gameId){
        var res = await mediator.Send(new StartNextRound.Request(new Guid(gameId)));
        if(res.IsFailed){
            logger.LogError($"Could not start round for game not found: {gameId}");
        }

        await Clients.All.SendAsync("NextRoundStarted", res.Value.CurrentRoundNumber);
        await Clients.All.SendAsync("ReceiveStatusMessage", "New round started!");
    }
}

