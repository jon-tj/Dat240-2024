/**
 * Represents a table of players in the game.
 * Updates automatically as the players list changes.
 */
class PlayerTable {
    constructor(containerElementId) {
        this.container = document.getElementById(containerElementId);
        this.players = []; // Set by property instead of argument since Js passes args by value instead of reference

        // Set up listening on this.players so we can automatically render
        this.checkPlayerCount = 0
        setInterval(()=>{
            if(this.players.length == this.checkPlayerCount) return;
            this.checkPlayerCount = this.players.length;
            this.render();
        }, 250); // 4 times every second
    }

    clear() {
        this.container.innerHTML="";
    }
    
    playerLeave(player) {
        this.players.splice(this.players.indexOf(player), 1);
        this.render();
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