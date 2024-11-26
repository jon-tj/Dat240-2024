using Microsoft.AspNetCore.SignalR;

public class ChatHub : Hub
{
    public async Task SendMessage(string user, string message)
    {
        await Clients.All.SendAsync("ReceiveMessage", user, message);
    }

    public async Task SendSingleFragment(string imageId, string fragmentPath)
    {
        await Clients.Caller.SendAsync("ReceiveFragment", imageId, fragmentPath);
    }

    public async Task SendAllFragments(string imageId, List<string> fragmentPaths)
    {
        await Clients.Caller.SendAsync("ReceiveAllFragments", imageId, fragmentPaths);
    }

}