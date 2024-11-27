using Microsoft.AspNetCore.SignalR;
using MediatR;
using Pictify.Features.Images.Application.Services;

public class ChatHub : Hub
{

    private readonly IMediator _mediator;

    public ChatHub(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task SendMessage(string user, string message)
    {
        await Clients.All.SendAsync("ReceiveMessage", user, message);
    }

    public async Task SendSingleFragment(string imageId, string fragmentFileName)
    {
        // Build the file path relative to the static file directory
        var fragmentPath = $"/images/{imageId}/{fragmentFileName}";

        // Send the path to the client
        await Clients.Caller.SendAsync("ReceiveFragment", imageId, fragmentPath);
    }
    public async Task SendAllFragments(string imageFolder)
    {
        Console.WriteLine($"SendAllFragments called with imageFolder: {imageFolder}");

        var imageDirectory = Path.Combine("db", "images", imageFolder);
        var fragmentFiles = Directory.GetFiles(imageDirectory, "*.png");
        var fragmentPaths = fragmentFiles.Select(f => $"/images/{imageFolder}/{Path.GetFileName(f)}").ToList();

        await Clients.Caller.SendAsync("ReceiveAllFragments", imageFolder, fragmentPaths);
    }



    

}

