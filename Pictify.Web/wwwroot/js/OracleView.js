class OracleView{
    constructor(containerId, ){
        this.container = document.getElementById(containerId);
        this.canvases = this.container.querySelectorAll("canvas");
        this.ctx = [];
        this.imageClicked = null;
        for(let canvas of this.canvases){
            this.ctx.push(canvas.getContext("2d"));
            canvas.addEventListener("click",()=>{
                let imageId = canvas.getAttribute("imageId");
                if(this.imageClicked) this.imageClicked(imageId);
            });
        }
    }
    popup(){
        this.container.classList.remove("hidden");
    }
    hide(){
        this.container.classList.add("hidden");
    }
}