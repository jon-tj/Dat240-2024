class Draw {
    static circle(ctx, x, y, radius, color = "red", lineWidth = 1) {
        ctx.fillStyle = color;
        ctx.lineWidth = lineWidth;
        ctx.beginPath();
        ctx.arc(x, y, radius, 0, 2 * Math.PI);
        ctx.fill();
    }
    static image(ctx, file, canvas) {
        if (file && file.type.startsWith("image/")) {
            const img = new Image();
            img.onload = () => {
                ctx.clearRect(0, 0, canvas.width, canvas.height);
                
                // Resize image if larger than canvas
                let { width, height } = img;
                const aspectRatio = width / height;

                if (width > canvas.width || height > canvas.height) {
                    if (width > height) {
                        width = canvas.width;
                        height = width / aspectRatio;
                    } else {
                        height = canvas.height;
                        width = height * aspectRatio;
                    }
                }

                // Center the image on the canvas
                const x = (canvas.width - width) / 2;
                const y = (canvas.height - height) / 2;
                ctx.drawImage(img, x, y, width, height);
            };
            img.src = URL.createObjectURL(file);
        } else {
            alert("Please upload a valid image file.");
        }
    }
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

class Draw {
    static circle(ctx, x, y, radius, color = "red", lineWidth = 1) {
        ctx.fillStyle = color;
        ctx.lineWidth = lineWidth;
        ctx.beginPath();
        ctx.arc(x, y, radius, 0, 2 * Math.PI);
        ctx.fill();
    }
    static image(ctx, file, canvasBackground, canvasForeGround) {
        if (file && file.type.startsWith("image/")) {
            const img = new Image();
            img.onload = () => {
                ctx.clearRect(0, 0, canvasBackground.width, canvasBackground.height);

                // Resize image if larger than canvas
                let { width, height } = img;
                const aspectRatio = width / height;
                canvasBackground.width = width;
                canvasBackground.height = height;
                
                canvasForeGround.width = width;
                canvasForeGround.height = height;
                
                /*
                if (width > canvasBackground.width || height > canvasBackground.height) {
                    if (width > height) {
                        width = canvasBackground.width;
                        height = width / aspectRatio;
                    } else {
                        height = canvasBackground.height;
                        width = height * aspectRatio;
                    }
                }*/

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
