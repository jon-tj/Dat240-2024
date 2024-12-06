/**
 * SignalR class for managing SignalR-based game communication.
 * This class establishes a connection with the SignalR hub, listens for various events, and exposes methods for sending messages and notifications.
 */
class SignalR{
    constructor(game){
        this.game = game;
        this.onGetMessage = null;
        this.onOracleRevealed = null;
        this.onPlayerJoined = null;
        this.onPlayerLeft = null;
        this.onAllImagePartsReceived = null;
        this.onSomeImagePartsReceived = null;
        this.onPlayerListReceived = null;
        this.onGuessedCorrect = null;
    }
    /**
     * Establishes a connection to the SignalR hub and sets up event listeners.
     */
    join(){
        this.connection = new signalR.HubConnectionBuilder()
        .withUrl("/chat")
        .build();

        this.connection.start().then(() => {
            console.log("Connected!");
            this.connection.invoke("PlayerJoin");
        }).catch(err => console.error("Error connecting to SignalR:", err));

        
        this.connection.on("PlayerJoined", (playerDto) => {
            console.log(playerDto);
            if(this.game.id!= playerDto.gameId){
                console.warn(`PlayerJoin message received on wrong game! Expected: ${this.game.id}. Got: ${playerDto.gameId}`);
                return;
            }
            let pl = new Player(playerDto.name, playerDto.id,GetPlayerState(playerDto.state));
            this.game.AddPlayer(pl);
            if(this.onPlayerJoined) this.onPlayerJoined(pl);
        });

        this.connection.on("PlayerLeft", (playerDto) => {
            for(var player of this.game.players){
                if(player.id == playerDto.id){
                    this.game.players.splice(this.game.players.indexOf(player), 1);
                    break;
                }
            }
            if(this.onPlayerLeft) this.onPlayerLeft(playerDto);
        });

        this.connection.on("GetPlayers", (playerDtos) => {
            this.game.players.splice(0,this.game.players.length)
            for(var p of playerDtos)
                this.game.AddPlayer(new Player(p.name,p.id,GetPlayerState(p.state)));
            
            if(this.onPlayerListReceived) this.onPlayerListReceived(this.game.players);
        });

        this.connection.on("PlayerStateChanged", (playerId, state) => {
            console.log(`Player ${playerId} state changed to ${state}`);
            
            const player = this.game.GetPlayer(playerId);
            if (!player) {
                console.warn(`Player with ID ${playerId} not found.`);
                return;
            }
        
            player.state = state;
        
            playerTable.render()
            switch(state){
                case "Guessing":
                    break;
                case "Left":
                    statusMessage.popup(`${player.name} has ${state}`);
                    break;
                default:
                    statusMessage.popup(`${player.name} is now ${state}!`);
                    break;
            }
        });

        this.connection.on("GetMessage", (messageDto) => {
            if(this.onGetMessage) this.onGetMessage(messageDto);
        });

        this.connection.on("OracleReveal", (player, part) => {
            if(this.onOracleRevealed) this.onOracleRevealed(player, part);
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
        this.connection.on("GuessCorrect", (playerDto)=>{
            console.log(`${playerDto.name} guessed correct!`);
            if(this.onGuessedCorrect) this.onGuessedCorrect(playerDto);
        });
        this.connection.on("PlayerStateChanged",(playerId, newState)=>{
            console.log(playerId,newState);
            if(this.onPlayerStateChanged) this.onPlayerStateChanged(playerId, newState);
        });
    }

    sendMessage(body, type=MessageType.Chat, audience=MessageAudience.All){
        body = body.trim();
        if (body == "") return;
        return this.connection.invoke("SendMessage", body, type, audience);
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
        this.connection.invoke("ImagePartClicked", imageId, partId)
            .catch(err => console.error("Error notifying players of image clicked:", err));
    }

    startNextRound(){
        this.connection.invoke("StartNextRound", this.game.id);
    }
    notifyChangePlayerState(state) {
        return this.connection.invoke("RequestChangePlayerState", state)
            .catch(err => console.error(`Error notifying state change for player:`, err));
    }
    notifyPlayerLeave(gameId, playerId){
        return this.connection.invoke("PlayerLeave", gameId, playerId)
            .catch(err => console.error(`Error notifying player leave for player ${playerId}:`, err));
    }
}