class MessageBoard{
    constructor(containerElementId){
        this.container = document.getElementById(containerElementId);
    }
    push(fromPlayer, message){
        let messageElement = document.createElement("div");
        messageElement.innerHTML = `
            <section class="message">
                <header>${fromPlayer.name} said:</header>
                <section>${message}</section>
            </section>`;
        this.container.appendChild(messageElement);
        messageElement.scrollIntoView({ behavior: "smooth" });
    }
}