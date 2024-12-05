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

    preloadImages(imageUrls) {
        const _this = this;
        return Promise.all(
            imageUrls.map((url) => 
                new Promise((resolve, reject) => {
                    const requestUrl = `${window.location.protocol}//${window.location.host}/${url}`;
                    const img = new Image();
                    img.onload = () => {
                        _this.imageCache.set(url, img);
                        resolve();
                    };
                    img.onerror = (error) => {
                        console.error(`Failed to preload image: ${requestUrl}`, error);
                        reject(error);
                    };
                    img.src = requestUrl;
                })
            )
        );
    }

    async isPixelTransparent(imageUrl, x, y) {
        const _this = this;
        return new Promise((resolve, reject) => {
            const img = _this.imageCache.get(imageUrl);
    
            if (!img) {
                console.error(`Image not found in cache: ${imageUrl}`);
                reject(new Error(`Image not preloaded: ${imageUrl}`));
                return;
            }

            const canvasTemp = document.createElement('canvas');
            const ctx = canvasTemp.getContext('2d');
            canvasTemp.width = img.width;
            canvasTemp.height = img.height;
    
            ctx.drawImage(img, 0, 0);
            const pixel = ctx.getImageData(x, y, 1, 1).data;
            resolve(pixel[3] !== 0);
        });
    }

    async getImagePartClicked(event) {
        const m = ImageCutter.getMousePos(event);

        // Loop through all image parts, check if we clicked on a 
        // transparent area, if not, its the correct image
        for (let i = 0; i < game.imagePartIds.length; i++) {
            const imageUrl = game.imagePartIds[i];
            const colored = await this.isPixelTransparent(imageUrl, m.x, m.y);

            console.log(colored);
            if (colored) {
                return imageUrl;
            }
        }
        return false;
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