using Microsoft.AspNetCore.SignalR;
using MediatR;
using Microsoft.Extensions.Configuration;
using Pictify.Features.Images.Application;
using Pictify.Features.Images.Application.Services;

namespace Pictify.Hubs;

public class ChatHub(IMediator mediator) : Hub
{
    public async void OnGet(string username){
        
        Console.WriteLine($"User {username} is connecting to the hub!");
        
        await Clients.All.SendAsync("PlayerJoin", username, Context.ConnectionId);

        // Call the base method to ensure normal SignalR processing
        await base.OnConnectedAsync();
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
    public async Task SendAllFragments(string imageId)
    {
        Console.WriteLine($"SendAllFragments called with imageFolder: {imageId}");
        var result = await mediator.Send(new GetFragmentIds.Request(Guid.Parse(imageId)));
        if (!result.IsSuccess)
        {
            Console.WriteLine($"Could not find image with ID {imageId}");
            return;
        }
        
        var fragmentIds = result.Value;
        
        

        await Clients.Caller.SendAsync("ReceiveAllFragments", imageId, fragmentIds);
    }
    
}

