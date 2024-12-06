const messageBoard = new MessageBoard("messages-container");
const game = new Game();
const playerTable = new PlayerTable("players-container");
playerTable.players = game.players; // Sync table view with game players list
const oracleView = new OracleView("oracle-view-container");
const statusMessage = new StatusMessage("game-status-message-container");
const imageUploadForm = new ImageUploadForm("upload-user-image");
const canvasImageHandler = new ImagePartOracleReveal();
const connection = new SignalR(game);
const canvasHandler = new CanvasHandler("game-canvas", "game-canvas-overlay");

const selectUserImageButton = document.getElementById("select-user-image-button");
const oracleTrueLabelSpan = document.getElementById("oracle-true-image-label");


function onStart(playerId, gameId){
    game.id = gameId;
    game.clientId = playerId;
    connection.join();
}

connection.onMessageReceived = (fromPlayer, msg)=>{
    messageBoard.push(fromPlayer,msg);
}

connection.onAllImagePartsReceived = (sources) => {
    Draw.images(sources, canvasHandler, opacity = 0.4, variance = 0.1);
    canvasImageHandler.preloadImages(sources);
}

connection.onSomeImagePartsReceived = (sources) => {
    Draw.images(sources, canvasHandler, opacity = 1);
}

connection.onStatusReceived = (message)=>{
    statusMessage.popup(message);
    console.log(message);
}

connection.onGuessedCorrect = (playerObj) => {
    game.GetPlayer(playerObj.id).score++;
}

connection.onPlayerStateChanged = (playerId, newState) =>{
    game.GetPlayer(playerId).state = GetPlayerState(newState);
    playerTable.render();
    if(game.GetClient().id == playerId && newState == PlayerStates.Oracle){
        onBecomeOracle();
    }
}

oracleView.imageClicked = (imageDto) => {
    canvasImageHandler.oracleImage = imageDto;
    oracleTrueLabelSpan.innerText = imageDto.label;
    connection.notifyImageClicked(imageDto.id);
    canvasImageHandler.imageId = imageDto.id;
    oracleView.hide();
    connection.startNextRound();
}

selectUserImageButton.onclick = function() {
    statusMessage.popup("Upload an image (choose file), then use your mouse to cut the image!", 5);
    imageUploadForm.popup();
    oracleView.hide();
    canvasHandler.clearScreen();
    game.GetClient().state = PlayerStates.OracleDrawing;
}

canvasHandler.canvasOverlay.onclick = async function(event) {
    if (game.GetClient().state != PlayerStates.Oracle) {
        return;
    }
    const m = canvasHandler.getMousePos(event);
    const url = await canvasImageHandler.getImagePartClicked(m);
    if (!url) {
        console.log("error getting url", url);
        return;
    }

    const urlParts = url.split("/");
    const imagePartId = urlParts[urlParts.length - 1];
    connection.notifyImagePartClicked(canvasImageHandler.oracleImage.id, [imagePartId]);
}

imageUploadForm.uploadUserImageButton.onclick = async function() {
    canvasHandler.clearScreen();
    const imageDto = await imageUploadForm.setupImageUpload();
    canvasImageHandler.oracleImage = imageDto;
    if (imageDto.id) {
        canvasImageHandler.imageId = imageDto.id;

        game.GetClient().state = PlayerStates.Oracle;
        connection.notifyImageClicked(imageDto.id);
        connection.startNextRound();
        imageUploadForm.hide();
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


function setPlayerState(state) {
    //game.GetClient().state = state;
    connection.setPlayerState(state)
        .then(() => {
            console.log(`Server notified of state change for player: ${game.clientId}`);
            statusMessage.popup(`${game.GetClient().name} is now ${game.GetClient().state}!`);
        })
        .catch((error) => {
            console.error("Failed to notify server of state change:", error);
        });
}

function sendMessage() {
    const message = document.getElementById("messageInput").value;
    connection.say(message)
    .then(() => {
        document.getElementById("messageInput").value = "";
    })
}

function ReadyPlayer(){
    connection.notifyChangePlayerState(PlayerStates.Ready);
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

        // Process each image ID
        for (const [index, imageDto] of imageDtos.entries()) {
            const partsResponse = await fetch(`/api/image/${imageDto.id}/parts`);
            const partsData = await partsResponse.json();

            Draw.combineImageParts(imageDto.id, partsData.value, oracleView.ctx[index]); // imageDto.id / imageId
            oracleView.canvases[index].setAttribute("imageId", imageDto.id);
            oracleView.canvases[index].setAttribute("imageLabel", imageDto.label);
        }

        // Show the popup
        oracleView.popup();

        game.GetClient().state = PlayerStates.Oracle;

    } catch (error) {
        console.error("Error during onBecomeOracle:", error);
    }
}


async function leaveGame(gameId){
    game.id = gameId;
    const clientPlayer = game.GetClient();
    const clientPlayerId = clientPlayer.id;
    await connection.notifyPlayerLeave(gameId, clientPlayerId)
        .then(() => {
            window.location.href = "/";
        });
}