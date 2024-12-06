
class GameUI {
    constructor() {
        this.messageBoard = new MessageBoard("messages-container");
        this.game = new Game();
        this.playerTable = new PlayerTable("players-container");
        this.playerTable.players = this.game.players; // Sync table view with game players list

        this.oracleView = new OracleView("oracle-view-container");
        this.statusMessage = new StatusMessage("game-status-message-container");
        this.imageUploadForm = new ImageUploadForm("upload-user-image", this.statusMessage);
        this.canvasImageHandler = new ImagePartOracleReveal();
        this.connection = new SignalR(this.game);
        this.canvasHandler = new CanvasHandler("game-canvas", "game-canvas-overlay");

        this.selectUserImageButton = document.getElementById("select-user-image-button");
        this.oracleTrueLabelSpan = document.getElementById("oracle-true-image-label");
        this.readyPlayerButton = document.getElementById("ready-player-button");
        this.sendMessageButton = document.getElementById("send-message-button");

        this.initEventListeners();
        this.initConnectionListeners();
    }

    initEventListeners() {
        this.selectUserImageButton.onclick = this.onSelectUserImage.bind(this);
        this.canvasHandler.canvasOverlay.onclick = this.onCanvasOverlayClick.bind(this);
        this.imageUploadForm.uploadUserImageButton.onclick = this.onUploadUserImage.bind(this);
        this.readyPlayerButton.onclick = this.onReadyPlayer.bind(this);
        this.sendMessageButton.onclick = this.sendMessage.bind(this);

        document.addEventListener("DOMContentLoaded", this.onDOMContentLoaded.bind(this));

        this.oracleView.imageClicked = this.onOracleImageClick.bind(this);
    }

    initConnectionListeners() {
        this.connection.onMessageReceived = this.onMessageReceived.bind(this);
        this.connection.onAllImagePartsReceived = this.onAllImagePartsReceived.bind(this);
        this.connection.onSomeImagePartsReceived = this.onSomeImagePartsReceived.bind(this);
        this.connection.onStatusReceived = this.onStatusReceived.bind(this);
        this.connection.onGuessedCorrect = this.onGuessedCorrect.bind(this);
        this.connection.onPlayerStateChanged = this.onPlayerStateChanged.bind(this);
        // this.connection.onImageClicked = this.onOracleImageClick.bind(this);
    }

    onStart(playerId, gameId) {
        this.game.id = gameId;
        this.game.clientId = playerId;
        this.connection.join();
    }

    // Handle incoming message
    onMessageReceived(fromPlayer, msg) {
        this.messageBoard.push(fromPlayer, msg);
    }

    // Handle all image parts received
    onAllImagePartsReceived(sources) {
        Draw.images(sources, this.canvasHandler, 0.4, 0.1);
        this.canvasImageHandler.preloadImages(sources);
    }

    // Handle some image parts received
    onSomeImagePartsReceived(sources) {
        Draw.images(sources, this.canvasHandler, 1);
    }

    // Handle status message received
    onStatusReceived(message) {
        this.statusMessage.popup(message);
        console.log(message);
    }

    // Handle a correct guess
    onGuessedCorrect(playerObj) {
        this.game.GetPlayer(playerObj.id).score++;
    }

    // Handle player state changes
    onPlayerStateChanged(playerId, newState) {
        this.game.GetPlayer(playerId).state = GetPlayerState(newState);
        this.playerTable.render();
        if (this.game.GetClient().id == playerId && newState == PlayerStates.Oracle) {
            this.onBecomeOracle();
        }
    }

    onSelectUserImage() {
        this.statusMessage.popup("Upload an image (choose file), then use your mouse to cut the image!", 5);
        this.imageUploadForm.popup();
        this.oracleView.hide();
        this.canvasHandler.clearScreen();
        this.game.GetClient().state = PlayerStates.OracleDrawing;
    }

    onCanvasOverlayClick(event) {
        if (this.game.GetClient().state !== PlayerStates.Oracle) return;

        const m = this.canvasHandler.getMousePos(event);
        this.handleImagePartClick(m);
    }

    async handleImagePartClick(mousePos) {
        const url = await this.canvasImageHandler.getImagePartClicked(mousePos);
        if (!url) {
            console.error("Error getting URL", url);
            return;
        }

        const imagePartId = url.split("/").pop();
        this.connection.notifyImagePartClicked(this.canvasImageHandler.oracleImage.id, [imagePartId]);
    }

    async onUploadUserImage() {
        this.canvasHandler.clearScreen();
        const imageDto = await this.imageUploadForm.setupImageUpload();
        this.canvasImageHandler.oracleImage = imageDto;

        if (imageDto.id) {
            this.canvasImageHandler.imageId = imageDto.id;
            this.game.GetClient().state = PlayerStates.Oracle;
            this.connection.notifyImageClicked(imageDto.id);
            this.connection.startNextRound();
            this.imageUploadForm.hide();
        }
    }

    onReadyPlayer() {
        this.connection.notifyChangePlayerState(PlayerStates.Ready);
    }

    async onBecomeOracle() {
        try {
            await this.selectOracleImage();
        } catch (error) {
            console.error("Error during onBecomeOracle:", error);
        }
    }

    async selectOracleImage() {
        this.connection.status("Oracle is selecting an image...", true);

        const optionsResponse = await fetch("/api/image/get-image-options");
        const data = await optionsResponse.json();
        if (data.isFailed) {
            console.error("Failed to get oracle image options!", data.reasons);
            return;
        }

        this.oracleView.currentImageOptions = data.value;
        await this.loadImageParts(data.value);

        this.oracleView.popup();
        this.game.GetClient().state = PlayerStates.Oracle;
    }

    async loadImageParts(imageDtos) {
        for (const [index, imageDto] of imageDtos.entries()) {
            const partsResponse = await fetch(`/api/image/${imageDto.id}/parts`);
            const partsData = await partsResponse.json();

            Draw.combineImageParts(imageDto.id, partsData.value, this.oracleView.ctx[index]);
            this.setupCanvasAttributes(this.oracleView.canvases[index], imageDto);
        }
    }

    setupCanvasAttributes(canvas, imageDto) {
        canvas.setAttribute("imageId", imageDto.id);
        canvas.setAttribute("imageLabel", imageDto.label);
    }
   
    onOracleImageClick(imageDto) {
        const imageId = imageDto.id;
        const imageLabel = imageDto.label;
        
        console.log(`Image clicked: ID = ${imageId}, Label = ${imageLabel}`);
    
        // Set image properties in the canvasImageHandler
        this.canvasImageHandler.oracleImage = imageDto;
        this.oracleTrueLabelSpan.innerText = imageLabel; // Update the label display
    
        // Update the imageId in the canvasImageHandler
        this.canvasImageHandler.imageId = imageId;
        this.oracleView.hide();
    
        // Send this click to the server to notify other players
        this.connection.notifyImageClicked(imageId);
        this.connection.startNextRound();
    }

    onDOMContentLoaded() {
        const messageInput = document.getElementById("messageInput");
        messageInput.addEventListener("keydown", (event) => {
            if (event.key === "Enter") {
                this.sendMessage();
                event.preventDefault();
            }
        });
    }

    sendMessage() {
        const message = document.getElementById("messageInput").value;
        this.connection.say(message)
            .then(() => {
                document.getElementById("messageInput").value = "";
            });
    }

    setPlayerState(state) {
        this.connection.setPlayerState(state)
            .then(() => {
                console.log(`Server notified of state change for player: ${this.game.clientId}`);
                this.statusMessage.popup(`${this.game.GetClient().name} is now ${this.game.GetClient().state}!`);
            })
            .catch((error) => {
                console.error("Failed to notify server of state change:", error);
            });
    }

    leaveGame(gameId) {
        this.game.id = gameId;
        const clientPlayer = this.game.GetClient();
        const clientPlayerId = clientPlayer.id;
        this.connection.notifyPlayerLeave(gameId, clientPlayerId)
            .then(() => {
                window.location.href = "/";
            });
    }
}

// Initialize Game UI
const gameUI = new GameUI();
