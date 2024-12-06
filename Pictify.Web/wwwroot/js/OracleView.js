/**
 * Class to manage the Oracle View, which displays canvases for the Oracle to select images.
 */
class OracleView{
    constructor(containerId){
        this.container = document.getElementById(containerId);
        this.canvases = this.container.querySelectorAll("canvas");
        this.ctx = [];
        this.imageClicked = null;
        this.currentImageOptions = [];

        const _this = this; 
        for(let i=0; i<this.canvases.length; i++){
            this.ctx.push(this.canvases[i].getContext("2d"));
            // Remember the index i since we pass it by value here ;)
            ((i)=>{
                _this.canvases[i].addEventListener("click",()=>{
                    if(_this.imageClicked) _this.imageClicked(_this.currentImageOptions[i]);
                });
            })(i);
        }
        
    }
    popup(){
        this.container.classList.remove("hidden");
    }
    hide(){
        this.container.classList.add("hidden");
    }
}