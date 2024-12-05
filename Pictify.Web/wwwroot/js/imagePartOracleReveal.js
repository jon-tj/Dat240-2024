class ImagePartOracleReveal {
    constructor() {
        this.imageId = "";
        this.imagePartIds = [];
        this.imageCache = new Map();
    }
    
    preloadImages(imageUrls) {
        console.log(imageUrls);
        this.imagePartIds = imageUrls;
        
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
        for (let i = 0; i < this.imagePartIds.length; i++) {
            const imageUrl = this.imagePartIds[i];
            const colored = await this.isPixelTransparent(imageUrl, m.x, m.y);

            console.log(colored);
            if (colored) {
                return imageUrl;
            }
        }
        return false;
    }

    static async fetchImagePart(url) {
        const endpoint = url; // `/api/image/${imageId}/parts/${partId}`;
    
        try {
            const response = await fetch(endpoint, {
                method: "GET",
                headers: {
                    "Accept": "image/png"
                }
            });
    
            if (!response.ok) {
                console.error(`Error: ${response.status} - ${response.statusText}`);
                return null; // Return null if the request fails
            }
    
            // return response;
            const blob = await response.blob();
            return URL.createObjectURL(blob); // Return the image URL
        } catch (error) {
            console.error("Fetch failed:", error);
            return null; // Return null on failure
        }
    }
}