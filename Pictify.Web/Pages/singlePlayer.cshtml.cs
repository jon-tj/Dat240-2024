
using MediatR;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pictify.Features.Users.Application.Services;
using Pictify.Features.Users.Data;
using Pictify.Features.Images.Application;
using Microsoft.AspNetCore.Authorization;
<<<<<<< HEAD
using Microsoft.AspNetCore.Authorization;
=======
using Microsoft.AspNetCore.Mvc;
>>>>>>> 5825504 (image uploading)

namespace Pictify.Web.Pages;

[Authorize]
[Authorize]
public class singlePlayerModel : PageModel {
    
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
    }

    public void OnGet()
    {
        if (User.Identity?.IsAuthenticated == false)
                {
                Response.Redirect("/Login"); 
                }
    }

    public async Task<IActionResult> OnPostUploadImage(IFormFile imageUpload, string guessword, string shapesJson)
    {
        shapesJson = string.IsNullOrEmpty(shapesJson) ? "[]" : shapesJson;
        var result = await _mediator.Send(new ImageUpload.Request(imageUpload, guessword, shapesJson));
        
        if (result.IsSuccess)
        {
            return Page();
        }

        // If registration fails, add the error message to ModelState
        ModelState.AddModelError(string.Empty, result.Errors.First().Message);
        return Page();
    }

}