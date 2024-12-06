namespace Pictify.Features.ImageGuessingGame.Application;

public enum MessageType{
    Chat,
    Status
}

public class MessageDto{
    public MessageDto(string body, string sender = "Server", Guid? senderId=null, MessageType type=MessageType.Chat)
    {
        Body = body;
        Sender = sender;
        SenderId = senderId ?? Guid.Empty;
        Type = type;
    }

    public string Body { get; set; }
    public string Sender { get; set; }
    public Guid SenderId { get; set; }
    public MessageType Type { get; set; }
}