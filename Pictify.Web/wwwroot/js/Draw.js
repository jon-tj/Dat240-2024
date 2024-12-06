class Draw {
    /**
     * Draws a circle on the canvas.
     * @param {CanvasRenderingContext2D} ctx - The canvas context on which to draw the circle.
     * @param {number} x - The x-coordinate of the center of the circle.
     * @param {number} y - The y-coordinate of the center of the circle.
     */
    static circle(ctx, x, y, radius, color = "red", lineWidth = 1) {
        ctx.fillStyle = color;
        ctx.lineWidth = lineWidth;
        ctx.beginPath();
        ctx.arc(x, y, radius, 0, 2 * Math.PI);
        ctx.fill();
    }
    /**
     * Draws an image on the canvas.
     * @param {File} file - The image file to draw.
     * @param {HTMLCanvasElement} canvasBackground - The background canvas.
     * @param {HTMLCanvasElement} canvasForeGround - The foreground canvas.
     */
    static image(ctx, file, canvasBackground, canvasForeGround) {
        // Draw one image
        if (file && file.type.startsWith("image/")) {
            const img = new Image();
            img.onload = () => {
                ctx.clearRect(0, 0, canvasBackground.width, canvasBackground.height);
                
                // Resize image if larger than canvas
                let { width, height } = img;

                canvasBackground.width = width;
                canvasBackground.height = height;
                
                canvasForeGround.width = width;
                canvasForeGround.height = height;

                // Center the image on the canvas
                const x = (canvasBackground.width - width) / 2;
                const y = (canvasBackground.height - height) / 2;
                ctx.drawImage(img, x, y, width, height);
            };
            img.src = URL.createObjectURL(file);
        } else {
            alert("Please upload a valid image file.");
        }
    }
    /**
     * Draws several images on the canvas with random opacity.
     * @param {Array<string>} sources - The list of image source URLs.
     * @param {Object} canvasHandler - The canvas handler object.
     * @param {number} [opacity=0.9] - The base opacity for the images.
     * @param {number} [variance=0] - The variance in opacity for each image.
     */
    static images(sources, canvasHandler, opacity = 0.9, variance = 0) {
        // Draw several images
        const img = new Image();
        img.onload = function () {
            const { width, height } = img;
            
            // Resize canvas and overlay once
            if (width != canvasHandler.canvas.width || height != canvasHandler.canvas.height) {
                canvasHandler.canvas.width = width;
                canvasHandler.canvas.height = height;
                canvasHandler.canvasOverlay.width = width;
                canvasHandler.canvasOverlay.height = height;
            }
    
            // Draw all images
            sources.forEach((source) => {
                const imgOverlay = new Image();
                imgOverlay.onload = function () {
                    const x = (canvasHandler.canvas.width - imgOverlay.width) / 2; // Center horizontally
                    const y = (canvasHandler.canvas.height - imgOverlay.height) / 2; // Center vertically

                    // To distinguish between images, we may want to vary the opacity 
                    const newOpacity = opacity + Math.random() * 2 * variance - variance;
                    canvasHandler.canvasOverlayCtx.globalAlpha = newOpacity;
                    canvasHandler.canvasOverlayCtx.drawImage(imgOverlay, x, y, imgOverlay.width, imgOverlay.height);
                    
                };
                imgOverlay.src = "../" + source;
            });
        };
        img.src = "../" + sources[0]; // Load the first image to determine canvas size

    }
    /**
     * Draws an image part on the canvas.
     * @param {string} url - The URL of the image part to be drawn.
     * @throws {Error} Throws an error if the image part cannot be fetched.
     */
    static async imagePart(url) {
        // Draw only imagepart on the guessing players screen
        try {
            const imageUrl = await imagePartOracleReveal.fetchImagePart(url);
            if (imageUrl) {
                // Fetch the image file as a blob
                const file = await fetch(imageUrl).then(res => res.blob());
    
                const img = new Image();
                img.onload = () => {

                    let { width, height } = img;
                    const x = (game.canvas.width - width) / 2; // Center the image horizontally
                    const y = (game.canvas.height - height) / 2; // Center the image vertically
    
                    game.ctx.drawImage(img, x, y, width, height);
                };
    
                // Set the image source to the blob URL
                img.src = URL.createObjectURL(file);
            } else {
                console.error("Failed to fetch image part.");
            }
        } catch (error) {
            console.error("Error updating canvas:", error);
        }
    }
    /**
     * Combines image parts and draws them on the canvas.
     */
    static combineImageParts(imageId, partIds, ctx){
        // Draw many image parts on the 3 image options the oracle can choose between. 
        partIds.forEach((id) => {
            const img = new Image();
            img.onload = function () {
                ctx.drawImage(img, 0,0,img.width,img.height,0,0,150,100); // Draw image centered
            };
            img.src = `../api/image/${imageId}/parts/${id}`;
        });
    }
    /**
     * Draws a polygon on the canvas.
     * @param {Array<Object>} corners - An array of objects defining the corner points of the polygon.
     * @param {string} color - The color to fill the polygon with.
     * @param {boolean} [clear=false] - Whether to clear the drawn area or not.
     */
    static polygon(ctx, corners, color, clear = false) {
        if (clear) {
            ctx.globalCompositeOperation = 'destination-out';
            ctx.restore();
        } else {
            ctx.fillStyle = color;
        }

        ctx.beginPath();
        ctx.moveTo(corners[0].x, corners[0].y);
        for (let i = 1; i < corners.length; i++) {
            ctx.lineTo(corners[i].x, corners[i].y);
        }
        ctx.closePath();
        ctx.fill();

        // Restore the drawing state
        ctx.restore();
        if (clear) {
            ctx.restore();
            ctx.globalCompositeOperation = 'source-over';
        }
    }

    static rectangle(ctx, x, y, width, height, color = "blue", lineWidth = 1) {
        ctx.fillStyle = color;
        ctx.lineWidth = lineWidth;
        ctx.beginPath();
        ctx.rect(x, y, width, height);
        ctx.fill();
    }
}