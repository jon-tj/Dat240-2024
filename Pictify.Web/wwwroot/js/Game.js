/**
 * Represents a game and manages players within it.
 */
class Game{
    constructor(){
        this.id = "";
        this.clientId = "";
        this.players = [];
    }

    GetPlayer(playerId){
        for(var player of this.players)
            if(player.id == playerId) return player;
        return null;
    }

    GetClient(){
        for(var player of this.players)
            if(player.id == this.clientId) return player;
        return null;
    }
    
    AddPlayer(playerObj){
        // If the player is already in the registered list, skip
        if(this.GetPlayer(playerObj.id) != null) return;
        this.players.push(playerObj);
    }
}