
const playersContainer = document.getElementById("players-container");
const players = [];
function registerPlayerUI(playerName, role = PlayerRoles.GUESSING){
    console.log("Registere");
    players.push(new Player(playerName,role,1,"Bronze"));
    let newPlayerRow = document.createElement("tr");
    newPlayerRow.classList.add(players.length%2==1?"dark":"light");
    newPlayerRow.innerHTML=`
                    <td>#${players.length}</td>
                    <td>${playerName}</td>
                    <td>${role}</td>`;
    playersContainer.appendChild(newPlayerRow);
}