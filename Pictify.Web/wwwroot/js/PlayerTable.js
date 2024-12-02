class PlayerTable {
    constructor(containerElementId) {
        this.container = document.getElementById(containerElementId);
        this.players = [];
    }
    push(player) {
        this.players.push(player);
        let row = document.createElement("tr");
        row.classList.add(this.players.length%2==1?"dark":"light");
        row.classList.add("player-table-row");
        row.innerHTML=`
            <td>#${this.players.length}</td>
            <td>${player.name}</td>
            <td>${player.role}</td>`;
        this.container.appendChild(row);
    }

    clear() {
        this.container.innerHTML="";
    }

    redo(players) {
        this.clear();
        for(var player of players) {
            this.push(player);
        }
    }
}