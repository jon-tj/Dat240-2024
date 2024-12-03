class Game{
    constructor(canvasId, canvasOverlayId){
        this.canvas = document.getElementById(canvasId);
        this.canvasOverlay = document.getElementById(canvasOverlayId);
        this.ctx = this.canvas.getContext("2d");
        this.overlayCtx = this.canvasOverlay.getContext("2d");
        this.players = [];

        this.id = "";
        this.imageId = "";
        this.imagePartIds = "";

        let _this = this;
        this.canvasOverlay.onclick = function(event) { _this.revealImage(event); }
    }

    static async isPixelTransparent(imageUrl, x, y) {
        return new Promise((resolve, reject) => {

            const img = new Image();
            img.src = `${window.location.protocol}//${window.location.host}/${imageUrl}`;

            img.onload = () => {

                const canvasTemp = document.createElement('canvas');
                const ctx = canvasTemp.getContext('2d');
                canvasTemp.width = img.width;
                canvasTemp.height = img.height;

                ctx.drawImage(img, 0, 0);
                const pixel = ctx.getImageData(x, y, 1, 1).data;
                resolve(pixel[3] !== 0);
            };

            img.onerror = (error) => {
                console.error("Failed to load image:", img.src, error);
            };
        });
    }

    async revealImage(event) {
        let m = ImageCutter.getMousePos(event);
        
        const results = [];
        for (let i = 0; i < game.imagePartIds.length; i++) {
            const imageUrl = game.imagePartIds[i];
            const colored = await Game.isPixelTransparent(imageUrl, m.x, m.y);

            if (colored) {
                console.log(m);
                console.log(`${window.location.protocol}//${window.location.host}/${imageUrl}`);
            }


        }
    }
}