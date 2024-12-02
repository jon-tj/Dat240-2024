class StatusMessage{
    constructor(containerId){
        this.container = document.getElementById(containerId);
        this.msg = this.container.querySelector(".message");
    }
    popup(msg, seconds = 3){
        this.msg.innerHTML = msg;
        this.container.classList.remove("hidden");
        setTimeout(()=>{
            this.container.classList.add("hidden");
        }, seconds*1000);
    }
}