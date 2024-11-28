const playerTable = new PlayerTable("players-container");
const messageBoard = new MessageBoard("messages-container");
const game = new Game();
const connection = new SignalR(game);

function onStart(name, id){
    const player = new Player(name, id, owner=true);
    connection.join(player);

    connection.onPlayerJoin = (newPlayer)=>{
        playerTable.push(newPlayer);
    }

    connection.onPlayerLeave = (newPlayer)=>{
        playerTable.redo(game.players);
    }

    connection.onReceiveMessage = (fromPlayer, msg)=>{
        messageBoard.push(fromPlayer,msg);
    }

}

document.addEventListener("DOMContentLoaded", () => {
    const canvas = document.getElementById("gameCanvas");
    const ctx = canvas.getContext("2d");

    // Set the canvas background to white
    ctx.fillStyle = "white";
    ctx.fillRect(0, 0, canvas.width, canvas.height);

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
