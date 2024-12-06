namespace Pictify.Features.ImageGuessingGame.Application;


public class MessageDto{
    public MessageDto(string body, string senderName = "Server", Guid? senderId=null, Type type = Type.Chat, Audience audience = Audience.All)
    {
        Body = body;
        SenderName = senderName;
        SenderId = senderId ?? Guid.Empty;
        this.type = type;
    }

    public string Body { get; set; }
    public string SenderName { get; set; }
    public Guid SenderId { get; set; }
    public Type type { get; set; }
    
    public enum Type{
        Chat,
        Status
    }

    public enum Audience{
        All,
        AllExceptCaller,
        Caller
    }
}