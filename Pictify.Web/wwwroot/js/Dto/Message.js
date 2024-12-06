const MessageType = Object.freeze({
    Chat: 0,
    Status: 1
});

const MessageAudience = Object.freeze({
    All: 0,
    AllExceptCaller: 1,
    Caller: 2
});

function GetMessageType(i) {
    for (let s in MessageType)
        if (MessageType[s] === i)
            return s;
    return null;
}

function GetMessageAudience(i) {
    for (let s in MessageAudience)
        if (MessageAudience[s] === i)
            return s;
    return null;
}