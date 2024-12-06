/**
 * Handles canvas drawing operations, including image uploads, mouse interactions,
 * and storing drawn shapes.
 */
class CanvasHandler {
    constructor(canvasId, canvasOverlayId) {
        this.canvas = document.getElementById(canvasId);
        this.canvasOverlay = document.getElementById(canvasOverlayId);
        this.canvasCtx = this.canvas.getContext("2d");
        this.canvasOverlayCtx = this.canvasOverlay.getContext("2d");
        this.canvasOriginalHeight = this.canvas.height;
        this.canvasOriginalWidth = this.canvas.width;
        this.mouse = {down: false, x: 0, y: 0, canvasDrawing: false};
        this.brushSize = 1;
        this.shapes = [[]];
        this.shapeColors = [];
        this.colorShapesData = {};
        
        // Setup site functionality
        this.imageUploadListener();
        this.DrawOnMouseDown();
    }

    clearScreen() {
        this.canvasCtx.clearRect(0, 0, this.canvas.width, this.canvas.height);
        this.canvasOverlayCtx.clearRect(0, 0, this.canvasOverlay.width, this.canvasOverlay.height);
    }

    imageUploadListener() {
        // Display image when uploaded
        document.addEventListener("DOMContentLoaded", () => {
            const imageUpload = document.getElementById("image-upload");
            imageUpload.addEventListener("change", (event) => {
                const file = event.target.files[0];
                Draw.image(this.canvasCtx, file, this.canvas, this.canvasOverlay);
            });
        });
    }
    /**
     * Returns the mouse position on the canvas overlay based on the event.
     * @param {Event} event - The mouse event.
     * @returns {Object} An object containing the x and y coordinates.
     */
    getMousePos(event) {
        // Get mouse position on canvas
        let canvasWidthRatio = this.canvasOverlay.width / this.canvasOriginalWidth;
        let canvasHeightRatio = this.canvasOverlay.height / this.canvasOriginalHeight;
        var rect = this.canvasOverlay.getBoundingClientRect();
        let pos = {
            x: Math.round((event.clientX - rect.left) * canvasWidthRatio),
            y: Math.round((event.clientY - rect.top) * canvasHeightRatio)
        };
        pos.x = Math.min(Math.max(0, pos.x), this.canvasOverlay.width);
        pos.y = Math.min(Math.max(0, pos.y), this.canvasOverlay.height);
        return pos;
    }
    /**
     * Returns an array of points between two given points.
     * @param {Object} p1 - The first point {x, y}.
     * @param {Object} p2 - The second point {x, y}.
     * @returns {Array} An array of points between p1 and p2.
     */
    getPointsBetween(p1, p2) {
        // Canvas mouse movement isnt ran enough to remember all pixels moved over, so we have to find those between.
        let x1 = p1.x, y1 = p1.y;
        let x2 = p2.x, y2 = p2.y;
        let points = [];

        let dx = Math.abs(x2 - x1);
        let dy = Math.abs(y2 - y1);
        let sx = x1 < x2 ? 1 : -1;
        let sy = y1 < y2 ? 1 : -1;
        let err = dx - dy;
    
        while (true) {

            points.push({ x: x1, y: y1 });    
            if (x1 === x2 && y1 === y2) break;

            let e2 = 2 * err;
            if (e2 > -dy) {
                err -= dy;
                x1 += sx;
            }
            if (e2 < dx) {
                err += dx;
                y1 += sy;
            }
        }
    
        return points;
    }
    /**
     * Starts the drawing process on mouse down and mouse move events.
     * Stores drawn shapes when the mouse is released.
     */
    async DrawOnMouseDown() {
        const _this = this;
        document.addEventListener("mousedown", function() { 
            if (gameUI.game.GetClient().state != PlayerStates.OracleDrawing) {
                return;
            }
            _this.mouse.down = true;
            _this.newShape = [];
        });
        document.addEventListener("mouseup", function(event) { 
            _this.mouse.down = false;
            if (!_this.mouse.canvasDrawing) {
                return;
            }

            _this.mouse.canvasDrawing = false;
            const m = _this.getMousePos(event);

            if (_this.newShape.length > 0) {
                _this.newShape.push( ..._this.getPointsBetween(_this.newShape[0], m));
            }

            _this.shapes.push(_this.newShape);
            _this.shapeColors.push(CanvasHandler.randomColor());

            for (let i = 0; i < _this.newShape.length; i++) {
                Draw.circle(_this.canvasOverlayCtx, _this.newShape[i].x, _this.newShape[i].y, _this.brushSize, "black");
            }
 
            Draw.polygon(_this.canvasOverlayCtx, _this.newShape, "", true);
            Draw.polygon(_this.canvasOverlayCtx, _this.newShape, _this.shapeColors[_this.shapes.length-2]);

            _this.storeShapes()
        });
        this.canvasOverlay.addEventListener("mousemove", (event) => {
            if (_this.mouse.down) {
                _this.mouse.canvasDrawing = true;
            }
        });

        document.addEventListener("mousemove", (event) => {
            if (!_this.mouse.down) {
                return
            };
            
            if (!_this.mouse.canvasDrawing) {
                return;
            }

            const m = _this.getMousePos(event);
            
            if (_this.newShape.length === 0) {
                _this.newShape.push( {x: m.x, y: m.y} );
                return;
            }

            const p1 = _this.newShape[_this.newShape.length-1];

            if (p1.x !== m && p1.y !== m.y) {
                _this.newShape.push( ..._this.getPointsBetween(p1, m));
            }

            for (let i = 0; i < _this.newShape.length; i++) {
                Draw.rectangle(_this.canvasOverlayCtx, _this.newShape[i].x, _this.newShape[i].y, _this.brushSize, _this.brushSize, "black")
            }
        });
        
    }
    /**
     * Stores drawn shapes by categorizing them based on their color.
     * The shape data is then stored in `colorShapesData`.
     */
    storeShapes() {
        const imageData = this.canvasOverlayCtx.getImageData(0, 0, this.canvasOverlay.width, this.canvasOverlay.height).data;

        // Categorize all drawned pixels into their corresponding colors
        let colorShapesDataTemp = {};
        for (let y = 0; y < this.canvasOverlay.height; y++) {
            for (let x = 0; x < this.canvasOverlay.width; x++) {

                const index = (y * this.canvasOverlay.width + x) * 4;

                // Extract RGBA values
                const r = imageData[index];
                const g = imageData[index + 1];
                const b = imageData[index + 2];
                const a = imageData[index + 3]; // Alpha

                // Skip anything that wasnt drawned on the canvas 
                // (drawned with rgba where a was 0.5 -> 255/2 = 128)
                if (a !== 128) continue;

                // Create a color key (use a string or a numeric representation)
                const colorKey = `${r},${g},${b}`;
                
                // Initialize color entry if not already present
                if (!(colorKey in colorShapesDataTemp)) {
                    colorShapesDataTemp[colorKey] = [];
                }

                // Add the current pixel's coordinates to the shape data
                colorShapesDataTemp[colorKey].push({ x, y });
            }
        }

        // Speed improvements
        // Now instead of sending all these pixels to the server for it to copy each pixel color 
        // onto a new transparent image, we send only the {x, y, width} data
        // Then we only need to send the data shapes = [shape1list, shape2list, ..]
        // or [{{x,y,width},{x,y,width}, ..}, ..]
        // or [
        //     {
        //         "shape": [
        //             { Y: 0, X: 0, Width: 2 },
        //             { Y: 0, X: 10,  Width: 5},
        //             { Y: 1, x: 0, Width: 15},
        //             { Y: 2, x: 0, Width: 20},
        //              ..
        //         ]
        //     },..
        // ];

        this.colorShapesData = [];
        const keys = Object.keys(colorShapesDataTemp);
        for (let key of keys) {
            let shape = colorShapesDataTemp[key];
            if (shape.length < 50) {
                continue; // Ignore very small shapes.. as they are likely bugs or misclicks.
            }

            let prevY = -1;
            let prevX = -1;
            let startX = -1;
            let startY = -1;
            let width = 1;

            // let leftMostCorners = [];
            let shapeData = {LeftmostCorners: []};
            for (let coordinate of shape) {
                if (coordinate.y > prevY) {

                    // New y coordinate detected, we should add the previous pixeldata {x,y,width}
                    if (startX != -1 && startY != -1) {
                        shapeData.LeftmostCorners.push({X: startX, Y: startY, Width: width});
                    }
                    prevY = startY = coordinate.y;
                    prevX = startX = coordinate.x;
                    width = 1;
                }

                if (coordinate.y == prevY) {

                    // This pixel followed the last one
                    if (prevX+1 == coordinate.x) {
                        prevX++;
                        width++;
                    } else {
                        
                        // This pixel appeared out of nowhere, as this shape border went 
                        // below this y-coordinate and then went up here again.
                        shapeData.LeftmostCorners.push({X: startX, Y: startY, Width: width});
                        prevY = startY = coordinate.y;
                        prevX = startX = coordinate.x;
                        width = 1;
                    }
                }
            }
            this.colorShapesData.push(shapeData);
        }
        
        // Send to the server..
        document.getElementById("shapesJson").value = JSON.stringify(this.colorShapesData);
    }

    static randomColor() {
        return `rgba(${Math.floor(Math.random() * 255)}, ${Math.floor(Math.random() * 255)}, ${Math.floor(Math.random() * 255)}, 0.5)`;
    }
}