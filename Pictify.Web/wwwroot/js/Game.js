class Game{
    constructor(canvasId, canvasOverlayId){
        this.canvas = document.getElementById(canvasId);
        this.canvasOverlay = document.getElementById(canvasOverlayId);
        this.ctx = this.canvas.getContext("2d");
        this.overlayCtx = this.canvasOverlay.getContext("2d");
        this.players = [];

        this.id = "";
    }
}