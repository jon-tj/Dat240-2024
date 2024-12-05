class OracleView{
    constructor(containerId){
        this.container = document.getElementById(containerId);
        this.canvases = this.container.querySelectorAll("canvas");
        this.ctx = [];
        for(let i=0; i<this.canvases.length; i++){
            // Remember the index i since we pass it by value here ;)
            ((i)=>{
                this.ctx.push(canvas.getContext("2d"));
                canvas.addEventListener("click",()=>{
                    if(this.imageClicked) this.imageClicked(currentImageOptions[i]);
                });
            })(i);
        }
        this.imageClicked = null;

        this.currentImageOptions = [];
    }
    popup(){
        this.container.classList.remove("hidden");
    }
    hide(){
        this.container.classList.add("hidden");
    }
}