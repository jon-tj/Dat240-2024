using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pictify.Features.ImageGuessingGame.Application;
using Pictify.Features.Users.Application;

namespace Pictify.Web.Pages;

[Authorize]
public class GameSetup(IMediator mediator) : PageModel
{
    public string UserId => User!.FindFirst(ClaimTypes.NameIdentifier)?.Value!;
    public string UserName => User!.FindFirst(ClaimTypes.Name)?.Value!;
    
    [BindProperty] public bool OracleRotate { get; set; } = false;
    [BindProperty] public int MaxPlayerCount { get; set; } = 8;
    [BindProperty] public int NumberOfRoundsToPlay { get; set; } = 3;
    [BindProperty] public int NumberOfBots { get; set; } = 0;
    [BindProperty] public string Name { get; set; } = "";
    public void OnGet()
    {
        Name = $"{UserName}'s game";
    }

    public async Task<IActionResult> OnPostStartGame()
    {
        var createRequest = await mediator.Send(new CreateGame.Request(
            Name,
            MaxPlayerCount,
            OracleRotate,
            NumberOfRoundsToPlay,
            NumberOfBots
        ));
        if(createRequest.IsFailed){

        }

        var userRequest = await mediator.Send(new GetUserById.Request(new Guid(UserId)));
        if(userRequest.IsFailed){
            
        }

        var gameId = createRequest.Value.Id;
        var joinRequest = await mediator.Send(new AddUserToGame.Request(gameId, userRequest.Value));
        if(joinRequest.IsFailed){

        }

        return RedirectToPage("/play");
    }
}