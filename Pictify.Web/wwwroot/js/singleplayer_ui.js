
const playersContainer = document.getElementById("players-container");
const players = [];
function registerPlayer(playerName, role = "Guessing"){
    players.push(playerName);
    let newPlayerRow = document.createElement("tr");
    newPlayerRow.classList.add(players.length%2==1?"dark":"light");
    newPlayerRow.innerHTML=`
                    <td>#${players.length}</td>
                    <td>${playerName}</td>
                    <td>${role}</td>`;
    playersContainer.appendChild(newPlayerRow);
}

registerPlayer("Jon","Oracle");
registerPlayer("Kiran");
registerPlayer("The Grinch");