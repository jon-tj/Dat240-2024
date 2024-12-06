const PlayerStates = Object.freeze({
    NotReady:0,
    Ready:1,
    Guessing:2,
    Oracle:3,
    OracleDrawing:4,
    Spectating:5,
    Left:6
});

function GetPlayerState(stateInt) {
    for (let s in PlayerStates) {
        if (PlayerStates[s] === stateInt) {
            return s; // Returns the state name (e.g., "GUESSING")
        }
    }
    return null; // Return null if the index is invalid
}

class Player{
    constructor(name, id, state=PlayerStates.NotReady, level=1, rank="Bronze", isClient=false){
        this.name = name;
        this.id = id;
        this.state = state;
        this.level = level;
        this.rank = rank;
        this.isClient = isClient;
        this.score = 0;
    }
}