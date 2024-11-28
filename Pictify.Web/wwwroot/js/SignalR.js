class SignalR{
    constructor(game){
        this.game = game;
        this.onMessageReceived = null;
        this.onOracleRevealed = null;
        this.onPlayerJoined = null;
        this.onPlayerLeft = null;
        this.onImagePartReceived = null;
        this.onGameEnded = null;
    }
    join(player){
        this.player = player;
        // Connect to SignalR hub
        this.connection = new signalR.HubConnectionBuilder()
        .withUrl("/chat")
        .build();

        this.connection.start().then(() => {
            console.log("Connected!");
            this.connection.invoke("PlayerJoin", this.game.id);
        }).catch(err => console.error("Error connecting to SignalR:", err));

        // Map SignalR events to the handlers
        this.connection.on("ReceiveMessage", (playerName, message) => {
            let playerDto = new Player(playerName, "--");
            if(this.onMessageReceived) this.onMessageReceived(playerDto, message);
        });
        this.connection.on("OracleReveal", (player, part) => {
            if(this.onOracleRevealed) this.onOracleRevealed(player, part);
        });
        this.connection.on("PlayerJoin", (name,connectionId, gameId) => {
            if(this.game.id==""){
                this.game.id = gameId;
            }
            if(this.game.id!= gameId){
                console.warn("PlayerJoin message received on wrong game!");
                return;
            }
            let playerDto = new Player(name, connectionId);
            this.game.players.push(playerDto);
            if(this.onPlayerJoined) this.onPlayerJoined(playerDto);
        });
        this.connection.on("PlayerLeave", (connectionId) => {
            let playerDto = null;
            for(var player of this.game.players){
                if(player.id == connectionId){
                    playerDto = player;
                    this.game.players.splice(this.game.players.indexOf(player), 1);
                    break;
                }
            }
            if(playerDto==null){
                console.log(`Player has already left. (Connection id: ${connectionId})`);
                return;
            }
            if(this.onPlayerLeft) this.onPlayerLeft(playerDto);
        });
        this.connection.on("ReceiveParts", (imageId, partIds) => {
            let sources = partIds.map((id) => `api/image/${imageId}/parts/${id}`);
            if(this.onImagePartReceived) this.onImagePartReceived(sources);
        });
        this.connection.on("GameEnd", ()=>{
            if(this.onGameEnded) this.onGameEnded();
        });
    }

    say(message){
        return this.connection.invoke("SendMessage", this.player.name, message);
    }

    getAllImageParts(imageId){
        this.connection.invoke("GetAllFragments", imageId)
            .catch(err => console.error("Error getting all fragments:", err));
    }
}