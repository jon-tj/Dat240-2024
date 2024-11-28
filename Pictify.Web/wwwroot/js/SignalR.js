class SignalR{
    constructor(){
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
        this.connection.on("PlayerJoin", (playerName,id) => {
            let playerDto = new Player(playerName, id);
            if(this.onPlayerJoin) this.onPlayerJoin(playerDto);
        });
        this.connection.on("PlayerLeave", (player) => {
            if(this.onPlayerLeave) this.onPlayerLeave(player);
        });
    }
    say(message){
        return this.connection.invoke("SendMessage", this.player.name, message);
    }
}