class SignalR{
    constructor(game){
        this.game = game;
        this.onMessageReceived = null;
        this.onStatusReceived = null;
        this.onOracleRevealed = null;
        this.onPlayerJoined = null;
        this.onPlayerLeft = null;
        this.onAllImagePartsReceived = null;
        this.onSomeImagePartsReceived = null;
        this.onGameEnded = null;
        this.onPlayerListReceived = null;
    }
    join(client){
        this.client = client;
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
        this.connection.on("ReceiveStatusMessage", (message) => {
            if(this.onStatusReceived) this.onStatusReceived(message);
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
            if(this.game.players.length==0)
                this.connection.invoke("GetPlayerList", this.game.id);
            else
                this.game.players.push(playerDto);
            if(this.onPlayerJoined) this.onPlayerJoined(playerDto);
        });
        this.connection.on("PlayerLeave", (playerId) => {
            let playerDto = null;
            for(var player of this.game.players){
                if(player.id == playerId){
                    playerDto = player;
                    this.game.players.splice(this.game.players.indexOf(player), 1);
                    break;
                }
            }
            if(playerDto==null){
                console.log(`Player has already left. (id: ${playerId})`);
                return;
            }
            if(this.onPlayerLeft) this.onPlayerLeft(playerDto);
        });
        this.connection.on("ReceivePlayerList", (playerIds) => {
            this.game.players=[];
            for(var playerId of playerIds){
                fetch(`../api/user/${playerId}`)
                .then(r=>r.json())
                .then(r=>{
                    this.game.players.push(new Player(r["value"],playerId));
                    if(this.onPlayerListReceived) this.onPlayerListReceived(this.game.players);
                })
            }
        });
        this.connection.on("ReceiveAllParts", (imageId, partIds) => {
            let sources = partIds.map((id) => `api/image/${imageId}/parts/${id}`);
            if(this.onAllImagePartsReceived) this.onAllImagePartsReceived(sources);
        });
        this.connection.on("ReceiveSomeParts", (imageId, partIds) => {
            let sources = partIds.map((id) => `api/image/${imageId}/parts/${id}`);
            if(this.onAllImagePartsReceived) this.onSomeImagePartsReceived(sources);
        });
        this.connection.on("GameEnd", ()=>{
            if(this.onGameEnded) this.onGameEnded();
        });
    }

    leave(){
        return this.connection.invoke("PlayerLeave", this.game.id);
    }

    say(message){
        return this.connection.invoke("SendMessage", this.client.name, message.trim());
    }

    status(message, ignoreCaller=true){
        return this.connection.invoke("SendStatusMessage", ignoreCaller, message.trim());
    }

    getAllImageParts(imageId){
        this.connection.invoke("GetAllImageParts", imageId)
            .catch(err => console.error("Error getting all fragments:", err));
    }

    notifyImageClicked(imageId){
        this.connection.invoke("ImageClicked", imageId)
            .catch(err => console.error("Error notifying players of image clicked:", err));
    }

    notifyImagePartClicked(imageId, partId){
        console.log(imageId, "\n---\n", partId);
        this.connection.invoke("ImagePartClicked", imageId, partId)
            .catch(err => console.error("Error notifying players of image clicked:", err));
    }
}