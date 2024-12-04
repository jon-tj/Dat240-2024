class PlayerTable {
    constructor(containerElementId) {
        this.container = document.getElementById(containerElementId);
        this.players = null;
    }

    clear() {
        this.container.innerHTML="";
    }

    render() {
        this.clear();
        for(var i=0; i<this.players.length; i++) {
            let row = document.createElement("tr");
            row.classList.add(i%2==0?"dark":"light");
            row.classList.add("player-table-row");
            let p = this.players[i];
            row.innerHTML=`
                <td>#${i+1}</td>
                <td>${p.name}</td>
                <td>${p.score} points</td>
                <td>${p.state.replace("NotReady","Not ready")}</td>`;
            this.container.appendChild(row);
        }
    }
}