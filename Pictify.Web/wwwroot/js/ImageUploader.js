/*
class ImageUploader{
    constructor(formElementId){
        this.uploadForm = document.getElementById(formElementId);
        
        this.handleSubmit = this.handleSubmit.bind(this); // Ensure `this` refers to the class instance
        this.uploadForm.addEventListener('submit', this.handleSubmit);

        this.onImageLoaded = null;
    }

    handleSubmit(event) {
        event.preventDefault();
        
        const formData = new FormData(this.uploadForm);
        const file = formData.get('file');

        if (file && file.type.startsWith('image/')) {
            const reader = new FileReader();

            // Read the file as a data URL
            reader.onload = () => {
                const img = new Image();
                img.onload = () => {
                    if(this.onImageLoaded)
                        this.onImageLoaded(img);
                };
                img.src = reader.result;
            };

            reader.readAsDataURL(file); // Start reading the file
        }
    }
}*/