const PlayerRoles = Object.freeze({
    GUESSING: "Guessing",
    SPECTATING: "Spectating",
    ORACLE: "Oracle",
    KICKED: "Kicked"
});

class Player{
    constructor(name, id, role=PlayerRoles.GUESSING, level=1, rank="Bronze", isHost=false, isClient=false){
        this.name = name;
        this.id = id;
        this.role = role;
        this.level = level;
        this.rank = rank;
        this.isHost = isHost;
        this.isClient = isClient;
    }
}