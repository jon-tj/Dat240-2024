const messageBoard = new MessageBoard("messages-container");
const game = new Game("game-canvas", "game-canvas-overlay");
const playerTable = new PlayerTable("players-container");
playerTable.players = game.players; // Sync table view with game players list
const oracleView = new OracleView("oracle-view-container");
const statusMessage = new StatusMessage("game-status-message-container");
const imageUploadForm = new ImageUpload();

const selectUserImageButton = document.getElementById("select-user-image-button");
const gameCanvasOverlay = document.getElementById("game-canvas-overlay");

const oracleTrueLabelSpan = document.getElementById("oracle-true-image-label");

const connection = new SignalR(game);

function onStart(playerId, gameId){
    game.id = gameId;
    game.clientId = playerId;
    connection.join();

    connection.onMessageReceived = (fromPlayer, msg)=>{
        messageBoard.push(fromPlayer,msg);
    }

    connection.onAllImagePartsReceived = (sources) => {
        game.imagePartIds = sources;
        Draw.images(sources, game, scaleCanvas = true, opacity = 0.3);

        if (game.IAmOracle) {
            game.preloadImages(game.imagePartIds);
        }
    }

    connection.onSomeImagePartsReceived = (sources) => {
        Draw.images(sources, game, scaleCanvas = false, opacity = 1);
    }

    connection.onStatusReceived = (message)=>{
        statusMessage.popup(message);
        console.log(message);
    }

    connection.onGuessedCorrect = (playerObj) => {
        game.GetPlayer(playerObj.id).score++;
    }

    oracleView.imageClicked = (imageDto) => {
        game.oracleImage = imageDto;
        oracleTrueLabelSpan.innerText = imageDto.label;
        connection.notifyImageClicked(imageDto.id);
        oracleView.hide();
        connection.startNextRound();
    }

    selectUserImageButton.onclick = function() {
        document.getElementById("user-upload-image").classList.remove("hidden");
        statusMessage.popup("Upload an image (choose file), then use your mouse to cut the image!", 5);
        oracleView.hide();
        // connection.notifyImageClicked(imageId);
    }

    gameCanvasOverlay.onclick = async function(event) {
        const url = await game.getImagePartClicked(event);
        if (!url) {
            return;
        }

        const urlParts = url.split("/");
        const imagePartId = urlParts[urlParts.length - 1];
        connection.notifyImagePartClicked(game.imageId, [imagePartId]);
    }

    imageUploadForm.uploadUserImageButton.onclick = async function() {
        const imageId = await imageUploadForm.setupImageUpload();
        if (imageId) {
            game.imageId = imageId;
            game.IAmOracle = true;
            connection.getAllImageParts(imageId);
            connection.startNextRound();
        }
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

async function onPlayerReady1() {
    clientPlayer = game.GetClient()
    
    clientPlayer.state = GetPlayerState(PlayerStates.Ready);

    
    playerTable.render();
    connection.notifyChangePlayerState(clientPlayer.id, clientPlayer.state)
        .then(() => {
            console.log(`Server notified of readiness for player: ${clientPlayer.id}`);
            statusMessage.popup(`${clientPlayer.name} is now ${clientPlayer.state}!`);
        })
        .catch((error) => {
            console.error("Failed to notify server of readiness:", error);
        });
}

async function onChangePlayerState(playerId, stateInt) {
    const clientPlayer = game.GetClient();
    
    playerId = clientPlayer.id;
    
    const newState = GetPlayerState(stateInt);
    
    clientPlayer.state = newState;

    playerTable.render();
    
    connection.notifyChangePlayerState(playerId, newState)
        .then(() => {
            console.log(`Server notified of state change for player: ${playerId}`);
            statusMessage.popup(`${clientPlayer.name} is now ${clientPlayer.state}!`);
        })
        .catch((error) => {
            console.error("Failed to notify server of state change:", error);
        });
}

async function onPlayerStateReady() {
    const clientPlayer = game.GetClient();
    await onChangePlayerState(clientPlayer.id, 1);
}

async function onBecomeOracle() {
    try {
        // Notify everyone that the oracle is selecting an image
        connection.status("Oracle is selecting an image...", true);

        // Fetch random image IDs to choose from
        const optionsResponse = await fetch("/api/image/get-image-options");
        const data = await optionsResponse.json();
        if(data.isFailed){
            console.error("Failed to get oracle image options!", data.reasons);
            return;
        }
        const imageDtos = data.value;
        oracleView.currentImageOptions = imageDtos;
        console.log(imageDtos);

        // Process each image ID
        for (const [index, imageDto] of imageDtos.entries()) {
            const partsResponse = await fetch(`/api/image/${imageDto.id}/parts`);
            const partsData = await partsResponse.json();

            combineImageParts(imageDto.id, partsData.value, oracleView.ctx[index]);
            oracleView.canvases[index].setAttribute("imageId", imageDto.id);
            oracleView.canvases[index].setAttribute("imageLabel", imageDto.label);
        }

        // Show the popup
        oracleView.popup();

        game.IAmOracle = true;
    } catch (error) {
        console.error("Error during onBecomeOracle:", error);
    }
}

async function fetchImagePart(url) {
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

// Automatically send message (without clicking send) with Enter key
document.addEventListener("DOMContentLoaded", () => {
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

function leaveGame(){
    connection.leave().then(()=>{ window.location = "/"; });
}