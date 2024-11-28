class SignalR{
    constructor(game){
        this.game = game;
        this.onReceiveMessage = null;
        this.onOracleReveal = null;
        this.onPlayerJoin = null;
        this.onPlayerLeave = null;
    }
    join(player){
        this.player = player;
        // Connect to SignalR hub
        this.connection = new signalR.HubConnectionBuilder()
        .withUrl("/chat")
        .build();

        this.connection.start().then(() => {
            console.log("Connected!");
            this.connection.invoke("OnGet", player.name);
        }).catch(err => console.error("Error connecting to SignalR:", err));

        // Map SignalR events to the handlers
        this.connection.on("ReceiveMessage", (playerName, message) => {
            let playerDto = new Player(playerName, "--");
            if(this.onReceiveMessage) this.onReceiveMessage(playerDto, message);
        });
        this.connection.on("OracleReveal", (player, part) => {
            if(this.onOracleReveal) this.onOracleReveal(player, part);
        });
        this.connection.on("PlayerJoin", (name,connectionId) => {
            let playerDto = new Player(name, connectionId);
            this.game.players.push(playerDto);
            if(this.onPlayerJoin) this.onPlayerJoin(playerDto);
        });
        this.connection.on("PlayerLeave", (connectionId) => {
            let playerDto = null;
            for(var player of this.game.players){
                if(player.id == connectionId){
                    playerDto = player;
                    this.game.players.splice(this.game.players.indexOf(player), 1);
                    break;
                }
            }
            if(playerDto==null){
                console.log(`Player has already left. (Connection id: ${connectionId})`);
                return;
            }
            if(this.onPlayerLeave) this.onPlayerLeave(playerDto);
        });
    }

    say(message){
        return this.connection.invoke("SendMessage", this.player.name, message);
    }
}