class MessageBoard{
    constructor(containerElementId){
        this.container = document.getElementById(containerElementId);
    }
    push(fromPlayer, message) {
        let messageElement = document.createElement("div");
        messageElement.innerHTML = `
            <section class="message">
                <header class="message-text">
                    <span class="player-name">${fromPlayer.name}</span>: ${message}
                </header>
            </section>`;
        this.container.appendChild(messageElement);
        messageElement.scrollIntoView({ behavior: "smooth" });
    }
}