class MessageBoard{
    constructor(containerElementId){
        this.container = document.getElementById(containerElementId);
    }
    push(fromPlayer, message){
        let row = document.createElement("tr");
        row.classList.add(this.players.length%2==1?"dark":"light");
        row.innerHTML=`
            <td>#${this.players.length}</td>
            <td>${playerName}</td>
            <td>${role}</td>`;
        playersContainer.appendChild(row);
    }
}