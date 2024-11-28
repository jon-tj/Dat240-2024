using Microsoft.AspNetCore.SignalR;
using MediatR;
using Microsoft.Extensions.Configuration;
using Pictify.Features.Images.Application;
using Pictify.Features.Images.Application.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Pictify.Features.ImageGuessingGame.Application;
using Pictify.Features.ImageGuessingGame.Domain;

namespace Pictify.Hubs;

public class ChatHub(IMediator mediator) : Hub
{
    [Authorize]
    public async void PlayerJoin(string gameId=""){
        if(gameId==string.Empty){
            var createGameResult = await mediator.Send(new CreateGame.Request());
            if(!createGameResult.IsSuccess){
                gameId = createGameResult.Value.Id.ToString();
            }else{
                Console.WriteLine("Failed to create game! ");
                foreach(var e in createGameResult.Reasons)
                    Console.WriteLine(e);
            }
        }

        string username = Context.User!.FindFirst(ClaimTypes.Name)?.Value!;
        Console.WriteLine($"User {username} is connecting to game '{gameId}'!");
        
        await Clients.All.SendAsync("PlayerJoin", username, Context.ConnectionId, gameId);
    }
    public async Task SendMessage(string user, string message)
    {
        await Clients.All.SendAsync("ReceiveMessage", user, message);
    }
    public async override Task OnDisconnectedAsync(Exception? exception)
    {
        await Clients.All.SendAsync("PlayerLeave", Context.ConnectionId);
    }

    public async Task SendSingleFragment(string imageId, string fragmentFileName)
    {
        // Build the file path relative to the static file directory
        var fragmentPath = $"/images/{imageId}/{fragmentFileName}";

        // Send the path to the client
        await Clients.Caller.SendAsync("ReceiveFragment", imageId, fragmentPath);
    }
    public async Task GetAllFragments(string imageId)
    {
        Console.WriteLine($"GetAllFragments called with imageFolder: {imageId}");
        var result = await mediator.Send(new GetFragmentIds.Request(Guid.Parse(imageId)));
        if (!result.IsSuccess)
        {
            Console.WriteLine($"Could not find image with ID {imageId}");
            return;
        }
        
        var fragmentIds = result.Value;
        
        await Clients.Caller.SendAsync("ReceiveParts", imageId, fragmentIds);
    }
    
}

