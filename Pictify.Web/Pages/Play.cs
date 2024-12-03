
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
public class singlePlayerModel : PageModel {
    private readonly ILogger<singlePlayerModel> _logger;
    
    // Since the endpoint is authorized, we will technically not get an error here :)
    public string UserName => User!.FindFirst(ClaimTypes.Name)?.Value!;
    public string UserId => User!.FindFirst(ClaimTypes.NameIdentifier)?.Value!;
    public string Errors;
    public Guid GameId = Guid.Empty;

    private readonly IMediator _mediator;
    private readonly UserContext _db;
    public singlePlayerModel(ILogger<singlePlayerModel> logger, IMediator mediator, UserContext db) {
        _mediator = mediator ?? throw new ArgumentNullException(nameof( mediator));
        _db = db ?? throw new ArgumentNullException(nameof(db));
        _logger = logger;
    }

    public async Task<IActionResult> OnGet()
    {
        // Will not occur since [Authorize] is used.
        if (User.Identity?.IsAuthenticated == false){
            Response.Redirect("/Login"); 
        }
        
        var getUserResult = await _mediator.Send(new GetUserById.Request(new Guid(UserId)));
        if(getUserResult.IsFailed){
            Errors = "Failed to find user: "+getUserResult.Errors.First().Message;
            return Page();
        }

        GameId = getUserResult.Value.ActiveGameId;
        if(GameId == Guid.Empty){
            return RedirectToPage("/index",pageHandler:"CreateGame");
        }

        return Page();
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