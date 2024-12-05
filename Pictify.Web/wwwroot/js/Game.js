class Game{
    constructor(canvasId, canvasOverlayId){
        this.canvas = document.getElementById(canvasId);
        this.canvasOverlay = document.getElementById(canvasOverlayId);
        this.ctx = this.canvas.getContext("2d");
        this.overlayCtx = this.canvasOverlay.getContext("2d");

        this.clientId = "";
        this.players = [];

        this.id = "";
        this.oracleImage = null;
        
        this.imagePartIds = [];
        this.IAmOracle = false;

        this.imageCache = new Map();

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

    clearScreen() {
        this.ctx.clearRect(0, 0, this.canvas.width, this.canvas.height);
        this.overlayCtx.clearRect(0, 0, this.canvasOverlay.width, this.canvasOverlay.height);
    }
    
    clearScreen() {
        this.ctx.clearRect(0, 0, this.canvas.width, this.canvas.height);
        this.overlayCtx.clearRect(0, 0, this.canvasOverlay.width, this.canvasOverlay.height);
    }
}