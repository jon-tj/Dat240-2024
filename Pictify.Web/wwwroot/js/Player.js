const PlayerRoles = Object.freeze({
    GUESSING: "Guessing",
    SPECTATING: "Spectating",
    ORACLE: "Oracle",
    KICKED: "Kicked"
});

class Player{
    constructor(name, id, role=PlayerRoles.GUESSING, level=1, rank="Bronze", owner=false){
        this.name = name;
        this.id = id;
        this.role = role;
        this.level = level;
        this.rank = rank;
        this.owner = owner;
    }
}

const player1 = new Player("Alice", PlayerRoles.GUESSING, 10, "Gold");
console.log("Test player:",player1);