class ImageUploadForm {
    constructor(containerId, statusMessage) {
        this.container = document.getElementById(containerId);
        this.uploadUserImageButton = document.getElementById("upload-user-image-button");
        this.file = document.getElementById("image-upload");
        this.guessword = document.getElementById("guessword");
        this.shapesJson = document.getElementById("shapesJson");
        this.statusMessage = statusMessage; // Set the statusMessage object
    }

    show() {
        this.container.hidden = false;
    }

    hide() {
        this.container.hidden = true;
    }

    async setupImageUpload() {
        const imageUpload = this.file.files[0];
        const guessword = this.guessword.value.trim();
        const shapesJson = this.shapesJson.value.trim();

        // Validation checks
        if (!imageUpload) {
            this.statusMessage.show("Please select an image to upload.");
            return;
        }
        if (guessword.length < 1) {
            this.statusMessage.show("Please select a guessword for the image.");
            return;
        }

        // Create FormData object to send the image and other data
        const formData = new FormData();
        formData.append("imageUpload", imageUpload);
        formData.append("guessword", guessword);
        formData.append("shapesJson", shapesJson);

        try {
            // Upload image via API
            const response = await fetch("/api/image/upload", {
                method: "POST",
                body: formData,
            });
            const json = await response.json();

            if (json.isFailed) {
                throw new Error(json.reasons);
            }

            if (json.value) {
                this.statusMessage.show("Image uploaded successfully!");
                console.log(json.value);
                return json.value;
            }
        } catch (error) {
            console.error("Error uploading image:", error);
            this.statusMessage.show("There was an error uploading the image.");
        }

        return false;
    }
}
