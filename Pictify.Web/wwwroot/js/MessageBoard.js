class MessageBoard{
    constructor(containerElementId){
        this.container = document.getElementById(containerElementId);
    }
    push(senderName, body) {
        let messageElement = document.createElement("div");
        messageElement.innerHTML = `
            <section class="message">
                <header class="message-text">
                    <span class="player-name">${senderName}</span>: ${body}
                </header>
            </section>`;
        this.container.appendChild(messageElement);
        messageElement.scrollIntoView({ behavior: "smooth" });
    }
}