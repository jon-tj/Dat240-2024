
using MediatR;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pictify.Features.Users.Application.Services;
using Pictify.Features.Users.Data;

namespace Pictify.Web.Pages;

public class singlePlayerModel : PageModel {
    
<<<<<<< HEAD
    private readonly ILogger<ChatHubModel> _logger;

    public singlePlayerModel(ILogger<ChatHubModel> logger)
    {
        _logger = logger;
=======
    private readonly ILogger<singlePlayerModel> _logger;
    public string userName="No user";

    private readonly IMediator _mediator;
    private readonly UserContext _db;
    public singlePlayerModel(ILogger<singlePlayerModel> logger, IMediator mediator, UserContext db) {
        _mediator = mediator ?? throw new ArgumentNullException(nameof( mediator));
        _db = db ?? throw new ArgumentNullException(nameof(db));
        _logger = logger;
        LoadUserData();
    }
    public async void LoadUserData(){
        
        Guid playerGuid = Guid.NewGuid(); // Debug stuff
        var getUserResponse = await _mediator.Send(new GetUserById.Request(playerGuid));
        if(getUserResponse.IsSuccess)
            userName = getUserResponse.Value.Username;
        else Console.WriteLine("Error: "+getUserResponse.Reasons.First().Message);
>>>>>>> b6804e800371b4642e7a09babe024bd1284ec265
    }

    public void OnGet()
    {
    }

}