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
        this.onGetAllImageParts = null;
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

        this.connection.on("PlayerStateChanged", (playerDto) => {
            statusMessage.show(`${playerDto.name} is now ${GetPlayerState(playerDto.state)}`);
            
            const player = this.game.GetPlayer(playerDto.id);
            if (!player) {
                console.warn(`Player with ID ${playerDto.id} not found.`);
                return;
            }
        
            player.state = playerDto.state;
            playerTable.render()
        });

        this.connection.on("GetMessage", (messageDto) => {
            if(this.onGetMessage) this.onGetMessage(messageDto);
        });

        this.connection.on("OracleReveal", (player, part) => {
            if(this.onOracleRevealed) this.onOracleRevealed(player, part);
        });

        this.connection.on("GetImageParts", (imageId, partIds) => {
            let sources = partIds.map((id) => `api/image/${imageId}/parts/${id}`);
            if(this.onGetImageParts) this.onGetImageParts(sources);
        });
        
        this.connection.on("GuessCorrect", (playerDto)=>{
            console.log(`${playerDto.name} guessed correct!`);
            if(this.onGuessedCorrect) this.onGuessedCorrect(playerDto);
        });

        this.connection.on("PlayerStateChanged",(playerDto)=>{
            if(this.onPlayerStateChanged) this.onPlayerStateChanged(playerDto);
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

    notifyImagePartClicked(imageId, partId){
        this.connection.invoke("ImagePartClicked", imageId, partId)
            .catch(err => console.error("Error notifying players of image clicked:", err));
    }

    startNextRound(){
        this.connection.invoke("StartNextRound");
    }
    notifyChangePlayerState(state) {
        return this.connection.invoke("SetPlayerState", state)
            .catch(err => console.error(`Error notifying state change for player:`, err));
    }
    leave(){
        return this.connection.invoke("PlayerLeave")
            .catch(err => console.error(`Error notifying player leave for player ${playerId}:`, err));
    }
}