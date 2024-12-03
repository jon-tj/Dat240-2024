const playerTable = new PlayerTable("players-container");
const messageBoard = new MessageBoard("messages-container");
const game = new Game("game-canvas", "game-canvas-overlay");
const oracleView = new OracleView("oracle-view-container");
// const oracleImageUploader = new ImageUploader("oracle-file-upload-form");
const statusMessage = new StatusMessage("game-status-message-container");


const selectUserImageButton = document.getElementById("selectUserImageButton");
const canvasDrawOverlay = document.getElementById("canvasDrawOverlay");

game.id = window.location.href+"?";
game.id = game.id.substring(game.id.indexOf("play")+5,game.id.indexOf("?")).replace("?","");

const connection = new SignalR(game);

function onStart(name, id){
    const clientPlayer = new Player(name, id, isClient=true);

    connection.onPlayerListReceived = (players)=>{
        playerTable.redo(players);
    }
    connection.join(clientPlayer, game.id);

    connection.onPlayerJoined = (p)=>{
        playerTable.push(p);
    }

    connection.onPlayerLeft = (p)=>{
        playerTable.redo(game.players);
    }

    connection.onMessageReceived = (fromPlayer, msg)=>{
        messageBoard.push(fromPlayer,msg);
    }

    connection.onImagePartsReceived = (sources) => {
        game.imagePartIds = sources;
        Draw.images(sources, game);
    }

    connection.onStatusReceived = (message)=>{
        statusMessage.popup(message);
        console.log(message);
    }

    oracleView.imageClicked = (imageId) => {
        game.imageId = imageId;
        console.log("Clicked on image ",imageId);
        connection.notifyImageClicked(imageId);
        oracleView.hide();
    }

    selectUserImage.onclick = function() {
        oracleView.hide();
        document.getElementById("userUploadImageForm").classList.remove("hidden");
        statusMessage.popup("Upload an image (choose file), then use your mouse to cut the image!", 5);
        // connection.notifyImageClicked(imageId);
    }
}

function combineImageParts(imageId, partIds, ctx){
    partIds.forEach((id) => {
        const img = new Image();
        img.onload = function () {
            ctx.drawImage(img, 0,0,img.width,img.height,0,0,150,100); // Draw image centered
        };
        img.src = `../api/image/${imageId}/parts/${id}`;
    });
}

async function onBecomeOracle() {
    try {
        // Notify everyone that the oracle is selecting an image
        connection.status("Oracle is selecting an image...", true);

        // Fetch random image IDs to choose from
        const choiceResponse = await fetch("/api/image/get-choice-ids");
        const choiceData = await choiceResponse.json();
        const imageIds = choiceData.value;

        // Process each image ID
        for (const [index, imageId] of imageIds.entries()) {
            const partsResponse = await fetch(`/api/image/${imageId}/parts`);
            const partsData = await partsResponse.json();

            combineImageParts(imageId, partsData.value, oracleView.ctx[index]);
            oracleView.canvases[index].setAttribute("imageId", imageId);
        }

        // Show the popup
        oracleView.popup();
    } catch (error) {
        console.error("Error during onBecomeOracle:", error);
    }
}

async function fetchImagePart(imageId, partId) {
    const endpoint = `/api/image/${imageId}/parts/${partId}`;

    try {
        const response = await fetch(endpoint, {
            method: "GET",
            headers: {
                "Accept": "image/png" // Specify the expected response format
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

document.addEventListener("DOMContentLoaded", () => {
    // Automatically send message (without clicking send) with Enter key
    const messageInput = document.getElementById("messageInput");
    messageInput.addEventListener("keydown", (event) => {
        if (event.key === "Enter") {
            sendMessage();
            event.preventDefault();
        }
    });
});

function sendMessage() {
    const message = document.getElementById("messageInput").value;
    connection.say(message)
    .then(() => {
        document.getElementById("messageInput").value = "";
    })
}