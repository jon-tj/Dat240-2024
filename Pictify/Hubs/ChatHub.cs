using Microsoft.AspNetCore.SignalR;

namespace Pictify.SharedKernel;

public class ChatHub : Hub
{
    public async Task SendMessage(string user, string message)
    {
        await Clients.All.SendAsync("ReceiveMessage", user, message);
    }

}