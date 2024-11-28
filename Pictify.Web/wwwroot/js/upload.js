class SiteFunction {
    static init() {

        // Global variables
        window.canvasOriginalWidth = 600;
        window.canvasOriginalHeight = 500;
        window.canvasBG = document.getElementById("gameCanvas");
        window.canvas = document.getElementById("canvasDrawOverlay");
        window.ctxBG = canvasBG.getContext("2d");
        window.ctx = canvas.getContext("2d");
        window.mouse = {down: false, x: 0, y: 0, canvasDrawing: false};
        window.brushSize = 1;
        window.shapes = [[]];
        window.shapeColors = [];
        window.colorShapesData = {};
        
        // Setup site functionality
        SiteFunction.imageUploadListener();
        SiteFunction.DrawOnMouseDown();
    }

    static imageUploadListener() {
        document.addEventListener("DOMContentLoaded", () => {
            const imageUpload = document.getElementById("imageUpload");
            imageUpload.addEventListener("change", (event) => {
                console.log("ok");
                const file = event.target.files[0];
                Draw.image(ctxBG, file, canvasBG, canvas);


                // Option 1 when time scale canvas size to size of the image, 
                // then use css to scale back down the canvas.
                // Option 2 when time Scale image in clientside
            });
        });
    }

    static getMousePos(event) {
        let canvasWidthRatio = canvas.width / canvasOriginalWidth;
        let canvasHeightRatio = canvas.height / canvasOriginalHeight;
        var rect = canvas.getBoundingClientRect();
        let pos = {
            x: Math.round((event.clientX - rect.left) * canvasWidthRatio),
            y: Math.round((event.clientY - rect.top) * canvasHeightRatio)
        };
        pos.x = Math.min(Math.max(0, pos.x), canvas.width);
        pos.y = Math.min(Math.max(0, pos.y), canvas.height);
        return pos;
    }

    static distance(coor1, coor2) {
        return Math.hypot(coor2.x - coor1.x, coor2.y - coor1.y);
    };

    // From vaakirhack v3 (Kiran Vaagen 2021)
    static rColor() {
        return `rgba(${Math.floor(Math.random() * 255)}, ${Math.floor(Math.random() * 255)}, ${Math.floor(Math.random() * 255)}, 0.5)`;
    }

    static getPointsBetween(p1, p2) {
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

    static async DrawOnMouseDown() {
        document.addEventListener("mousedown", function() { 
            mouse.down = true;
            window.newShape = [];
        });
        document.addEventListener("mouseup", function() { 
            mouse.down = false;
            if (!mouse.canvasDrawing) {
                return;
            }

            mouse.canvasDrawing = false;
            const m = SiteFunction.getMousePos(event);

            if (newShape.length > 0) {
                newShape.push( ...SiteFunction.getPointsBetween(newShape[0], m));
            }

            shapes.push(newShape);
            shapeColors.push(SiteFunction.rColor());

            for (let i = 0; i < newShape.length; i++) {
                Draw.circle(ctx, newShape[i].x, newShape[i].y, brushSize, "black");
            }
 
            Draw.polygon(ctx, newShape, "", true);
            Draw.polygon(ctx, newShape, shapeColors[shapes.length-2]);

            SiteFunction.storeShapes()
        });
        canvas.addEventListener("mousemove", (event) => {
            if (mouse.down) {
                mouse.canvasDrawing = true;
            }
        });

        document.addEventListener("mousemove", (event) => {
            if (!mouse.down) {
                return
            };
            
            if (!mouse.canvasDrawing) {
                return;
            }

            const m = SiteFunction.getMousePos(event);
            
            if (newShape.length === 0) {
                newShape.push( {x: m.x, y: m.y} );
                return;
            }

            const p1 = newShape[newShape.length-1];

            if (p1.x !== m && p1.y !== m.y) {
                newShape.push( ...SiteFunction.getPointsBetween(p1, m));
            }

            for (let i = 0; i < newShape.length; i++) {
                Draw.rectangle(ctx, newShape[i].x, newShape[i].y, brushSize, brushSize, "black")
            }
        });
        
    }

    static storeShapes() {
        const imageData = ctx.getImageData(0, 0, canvas.width, canvas.height).data;

        // Categorize all drawned pixels into their corresponding colors
        let colorShapesDataTemp = {};
        for (let y = 0; y < canvas.height; y++) {
            for (let x = 0; x < canvas.width; x++) {

                const index = (y * canvas.width + x) * 4;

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

        console.log(colorShapesDataTemp);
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

        window.colorShapesData = [];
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
                        // leftMostCorners.push( {x: startX, y: startY, width: width});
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
                        // shapeData.leftmostcorners.push({x: startX, y: startY, width: width});
                        // leftMostCorners.push( {x: startX, y: startY, width: width});
                        prevY = startY = coordinate.y;
                        prevX = startX = coordinate.x;
                        width = 1;
                    }
                }
            }
            // window.colorShapesData.push(leftMostCorners);
            window.colorShapesData.push(shapeData);
        }
        
        // Send to the server..
        document.getElementById("shapesJson").value = JSON.stringify(colorShapesData);
    }
}

SiteFunction.init();