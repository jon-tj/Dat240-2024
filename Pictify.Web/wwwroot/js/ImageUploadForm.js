class ImageUploadForm {
    constructor(containerId) {
        this.container = document.getElementById(containerId);
        this.uploadUserImageButton = document.getElementById("upload-user-image-button");
        this.file = document.getElementById("image-upload");
        this.guessword = document.getElementById("guessword");
        this.shapesJson = document.getElementById("shapesJson");
    }

    popup() {
        this.container.hidden = false;
    }

    hide() {
        this.container.hidden = true;
    }
    
    async setupImageUpload() {
        const imageUpload = this.file.files[0];
        const guessword = this.guessword.value;
        const shapesJson = this.shapesJson.value;

        if (!imageUpload) {
            statusMessage.popup("Please select an image to upload.");
            return;
        }
        if (guessword.length < 1) {
            statusMessage.popup("Please select a guessword for the image");
            return;
        }

        // Create a FormData object to send the image and other form data
        const formData = new FormData();
        formData.append("imageUpload", imageUpload);
        formData.append("guessword", guessword);
        formData.append("shapesJson", shapesJson);
    
        try {
            const response = await fetch("/api/image/upload", {
                method: "POST",
                body: formData,
            });
            const json = await response.json();
            console.log(json);
            if (json.isFailed) {
                throw new Error(json.reasons);
            }
        
            if (json.value) {
                statusMessage.popup("Image uploaded successfully!");
                console.log(json.value);
                return json.value;
            }
        }
        catch (error) {
            console.error("Error uploading image:", error);
            statusMessage.popup("There was an error uploading the image.");
        }
        
        return false;
    }
}