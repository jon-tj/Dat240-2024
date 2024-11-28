const playerTable = new PlayerTable("players-container");
const messageBoard = new MessageBoard("messages-container");
const game = new Game("game-canvas");
game.id = window.location.href+"?";
game.id = game.id.substring(game.id.indexOf("play")+5,game.id.indexOf("?")).replace("?","");

const connection = new SignalR(game);

function onStart(name, id){
    const host = new Player(name, id, isHost=true);

    connection.onPlayerListReceived = (players)=>{
        playerTable.redo(players);
    }
    connection.join(host, game.id);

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
        let imageId = sources[0].substring(10,46);
        sources.forEach((source) => {
            const img = new Image();
            img.onload = function () {
                const x = (game.canvas.width - img.width) / 2; // Center horizontally
                const y = (game.canvas.height - img.height) / 2; // Center vertically
                game.ctx.drawImage(img, x, y); // Draw image centered
            };
            img.src = "../"+source;
        });
    }
}

function onBecomeOracle(){
    // Get some random image ids we can choose from
    fetch("http://localhost:5132/api/image/get-ids")
    .then(r=>r.json())
    .then(r=>{
        let imageIds = r["value"];
        console.log(imageIds);
        connection.getAllImageParts(imageIds[0]);
    })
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
