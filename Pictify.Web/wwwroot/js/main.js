const playerTable = new PlayerTable("players-container");
const messageBoard = new MessageBoard("messages-container");
const game = new Game("game-canvas");
game.id = window.location.href+"?";
game.id = game.id.substring(game.id.indexOf("play")+5,game.id.indexOf("?")).replace("?","");

const connection = new SignalR(game);

function onStart(name, id){
    const host = new Player(name, id, isHost=true);
    connection.onPlayerListReceived = (_)=>{
        playerTable.redo();
    }
    connection.join(host, game.id);

    connection.onPlayerJoined = (newPlayer)=>{
        playerTable.push(newPlayer);
    }

    connection.onPlayerLeft = (newPlayer)=>{
        playerTable.redo(game.players);
    }

    connection.onMessageReceived = (fromPlayer, msg)=>{
        messageBoard.push(fromPlayer,msg);
    }

    connection.onImagePartReceived = (sources) => {
        sources.forEach((source) => {
            const img = new Image();
            img.onload = function () {
                const x = (game.canvas.width - img.width) / 2; // Center horizontally
                const y = (game.canvas.height - img.height) / 2; // Center vertically
                game.ctx.drawImage(img, x, y); // Draw image centered
            };
            img.src = source;
        });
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


function getFragments(imageId = "01602408-1B17-4EA0-AAB9-A7597A92ED2C") {
    connection.connection.invoke("GetAllFragments", imageId)
        .catch(err => console.error("Error getting all fragments:", err));
}

function sendMessage() {
    const message = document.getElementById("messageInput").value;
    connection.say(message)
    .then(() => {
        document.getElementById("messageInput").value = "";
    })
}
