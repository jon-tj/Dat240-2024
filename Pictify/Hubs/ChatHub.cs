using Microsoft.AspNetCore.SignalR;
using MediatR;
using Pictify.Features.Images.Application;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Pictify.Features.ImageGuessingGame.Application;
using Pictify.Features.Users.Application.Services;

namespace Pictify.Hubs;

public class ChatHub(IMediator mediator) : Hub
{
    [Authorize]
    public async void PlayerJoinOrCreate(string gameId=""){
        string username = Context.User!.FindFirst(ClaimTypes.Name)?.Value!;
        var userGuid = new Guid(Context.User!.FindFirst(ClaimTypes.NameIdentifier)?.Value!);

        // If no game ID is provided, we want to create a new game.
        // This should only be allowed if the player is not already in a game.
        if(gameId==string.Empty){
            // Check if player is in a game already
            var getUserResult = await mediator.Send(new GetUserById.Request(userGuid));
            if(getUserResult.IsSuccess){
                if(getUserResult.Value.ActiveGameId!=Guid.Empty){
                    gameId = getUserResult.Value.ActiveGameId.ToString();
                    Console.WriteLine($"User is already in a game! Transferring to game {gameId}...");
                }else{
                    // If player was not found in any games, create a new game
                    var createGameResult = await mediator.Send(new CreateGame.Request(name:username+"'s game"));
                    if(createGameResult.IsSuccess){
                        gameId = createGameResult.Value.Id.ToString();
                        Console.WriteLine($"Created a new game with id {gameId}");
                    }else{
                        Console.WriteLine("Failed to create game! ");
                    }
                }
            }

        }
        try{
            Guid gameIdGuid = new Guid(gameId);
            var addPlayerResult = await mediator.Send(new AddPlayerToGame.Request(gameIdGuid, userGuid));
            /*if(!addPlayerResult.IsSuccess){
                Console.WriteLine("Game not found or player already in game!");
                return;
            }*/
        }catch(Exception){
            Console.WriteLine("Invalid Guid passed to PlayerJoin method in Hub");
        }

        Console.WriteLine($"User {username} is connecting to game '{gameId}'!");
        
        await Clients.All.SendAsync("PlayerJoin", username, userGuid, gameId);
    }
    
    [Authorize]
    public async void PlayerLeave(string gameId){
        string username = Context.User!.FindFirst(ClaimTypes.Name)?.Value!;
        var userGuid = new Guid(Context.User!.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
        try{
            Guid gameIdGuid = new Guid(gameId);
            var remPlayerResult = await mediator.Send(new RemovePlayerFromGame.Request(gameIdGuid, userGuid));
            if(!remPlayerResult.IsSuccess){
                Console.WriteLine("Game not found or player not in game!");
                return;
            }
        }catch(Exception){
            Console.WriteLine("Invalid Guid passed to PlayerJoin method in Hub");
        }
        Console.WriteLine($"User {username} left game '{gameId}'!");
        
        await Clients.All.SendAsync("PlayerLeave", username, userGuid, gameId);
    }
    
    public async void GetPlayerList(string gameId){
        try{
            var getGameResult = await mediator.Send(new GetGameById.Request(new Guid(gameId)));
            if(getGameResult.IsSuccess)
                await Clients.Caller.SendAsync("ReceivePlayerList", getGameResult.Value.PlayerIds);
        }catch(Exception){
            Console.WriteLine("Invalid Guid passed to PlayerJoin method in Hub");
        }
    }
    
    public async void GetPlayerName(string playerId){
        try{
            var getUserResult = await mediator.Send(new GetUserById.Request(new Guid(playerId)));
            if(getUserResult.IsSuccess)
                await Clients.Caller.SendAsync("ReceivePlayerName", getUserResult.Value.Username);
        }catch(Exception){
            Console.WriteLine("Invalid Guid passed to PlayerJoin method in Hub");
        }
    }

    public async Task SendMessage(string user, string message)
    {
        await Clients.All.SendAsync("ReceiveMessage", user, message);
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
    public async override Task OnDisconnectedAsync(Exception? exception)
    {
        var userGuid = new Guid(Context.User!.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
        await Clients.All.SendAsync("PlayerLeave", userGuid);
    }

    public async Task GetAllImageParts(string imageId)
    {
        Console.WriteLine($"GetAllImageParts called with imageFolder: {imageId}");
        var result = await mediator.Send(new GetFragmentIds.Request(Guid.Parse(imageId)));
        if (!result.IsSuccess)
        {
            Console.WriteLine($"Could not find image with ID {imageId}");
            return;
        }
        await Clients.All.SendAsync("ReceiveParts", imageId, result.Value);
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
        await Clients.All.SendAsync("ReceiveParts", imageId, result.Value);
    }
    
}

