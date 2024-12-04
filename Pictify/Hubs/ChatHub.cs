using Microsoft.AspNetCore.SignalR;
using MediatR;
using Pictify.Features.Images.Application;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Pictify.Features.ImageGuessingGame.Application;
using Pictify.Features.Users.Application;

namespace Pictify.Hubs;

public class ChatHub(IMediator mediator) : Hub
{
    
    string UserName => Context.User!.FindFirst(ClaimTypes.Name)?.Value!;
    Guid UserId => new Guid(Context.User!.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
    
    [Authorize]
    public async void PlayerJoin(string gameId){
        Console.WriteLine($"User {UserName} is connecting to game '{gameId}'!");
        await Clients.All.SendAsync("PlayerJoin", UserName, UserId, gameId);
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
    public override async Task OnDisconnectedAsync(Exception? exception)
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

