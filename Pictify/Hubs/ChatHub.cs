using Microsoft.AspNetCore.SignalR;

public class ChatHub : Hub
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

}