
using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pictify.Features.Users.Application.Services;
using Pictify.Features.Users.Data;
using Pictify.Features.Images.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Pictify.Web.Pages;


[Authorize]
[Authorize]
public class singlePlayerModel : PageModel {
    
    [BindProperty(SupportsGet = true)]
    public string? Id { get; set; }

    private readonly ILogger<singlePlayerModel> _logger;
    public string userName="No user";
    public string userId="";

    private readonly IMediator _mediator;
    private readonly UserContext _db;
    public singlePlayerModel(ILogger<singlePlayerModel> logger, IMediator mediator, UserContext db) {
        _mediator = mediator ?? throw new ArgumentNullException(nameof( mediator));
        _db = db ?? throw new ArgumentNullException(nameof(db));
        _logger = logger;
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
                
        userName = User!.FindFirst(ClaimTypes.Name)?.Value!;
        userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value!;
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