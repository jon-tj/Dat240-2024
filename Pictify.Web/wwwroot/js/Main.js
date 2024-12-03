const playerTable = new PlayerTable("players-container");
const messageBoard = new MessageBoard("messages-container");
const game = new Game("game-canvas", "game-canvas-overlay");
const oracleView = new OracleView("oracle-view-container");
// const oracleImageUploader = new ImageUploader("oracle-file-upload-form");
const statusMessage = new StatusMessage("game-status-message-container");


const selectUserImageButton = document.getElementById("selectUserImageButton");
const canvasDrawOverlay = document.getElementById("canvasDrawOverlay");

const connection = new SignalR(game);

function onStart(username, playerId, gameId){
    const clientPlayer = new Player(username, playerId, isClient=true);
    game.id = gameId;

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
        Draw.images(sources, game);
    }

    connection.onStatusReceived = (message)=>{
        statusMessage.popup(message);
        console.log(message);
    }

    oracleView.imageClicked = (imageId) => {
        console.log("Clicked on image ",imageId);
        connection.notifyImageClicked(imageId);
        oracleView.hide();
    }

    selectUserImage.onclick = function() {
        oracleView.hide();
        document.getElementById("userUploadImageForm").classList.remove("hidden");
        statusMessage.popup("Upload an image (choose file), then use your mouse to cut the image!", 5);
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

function onBecomeOracle(){
    // Tell everyone the oracle is selecting an image
    connection.status("Oracle is selecting image...", ignoreCaller=true);

    // Get some random image ids we can choose from
    fetch("/api/image/get-choice-ids")
    .then(r=>r.json())
    .then(r=>{
        let imageIds = r["value"];
        for(let i in imageIds){
            let imageId = imageIds[i];
            fetch(`/api/image/${imageId}/parts`)
            .then(r=>r.json())
            .then(r=>{
                combineImageParts(imageId, r["value"], oracleView.ctx[i]);
                oracleView.canvases[i].setAttribute("imageId",imageId);
            });
        }
        oracleView.popup();
    });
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