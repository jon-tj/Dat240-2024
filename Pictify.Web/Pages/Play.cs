
using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pictify.Features.Users.Data;
using Pictify.Features.Images.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pictify.Features.ImageGuessingGame.Application;
using Pictify.Features.ImageGuessingGame.Domain;
using Pictify.Features.Users.Application;

namespace Pictify.Web.Pages;


[Authorize]
public class SinglePlayerModel : PageModel {
    private readonly ILogger<SinglePlayerModel> _logger;
    
    // Since the endpoint is authorized, we will technically not get an error here :)
    public string UserName => User!.FindFirst(ClaimTypes.Name)?.Value!;
    public string UserId => User!.FindFirst(ClaimTypes.NameIdentifier)?.Value!;
    public string Errors="";
    public Guid GameId = Guid.Empty;
    [BindProperty]
    public GameDto? Game {get;set;}

    private readonly IMediator _mediator;
    private readonly UserContext _db;
    public SinglePlayerModel(ILogger<SinglePlayerModel> logger, IMediator mediator, UserContext db) {
        _mediator = mediator ?? throw new ArgumentNullException(nameof( mediator));
        _db = db ?? throw new ArgumentNullException(nameof(db));
        _logger = logger;
    }

    public async Task<IActionResult?> LoadUser(){
        var getUserResult = await _mediator.Send(new GetUserById.Request(new Guid(UserId)));
        if(getUserResult.IsFailed){
            _logger.LogInformation($"User id not found {UserId}");
            //Errors = "Failed to find user: "+getUserResult.Errors.First().Message;
            return RedirectToPage("/login");
        }
        GameId = getUserResult.Value.ActiveGameId;
        return null;
    }
    public async Task<IActionResult?> LoadGame(){
        var getGameResult = await _mediator.Send(new GetGameById.Request(GameId));
        if(getGameResult.IsFailed){
            _logger.LogInformation($"Game id not found {GameId}");
            return RedirectToPage("/index");
        }
        Game = getGameResult.Value;
        return null;
    }
    public async Task<IActionResult> OnGet()
    {
        var redir = await LoadUser();
        if(redir is not null) return redir;
        
        redir = await LoadGame();
        if(redir is not null) return redir;

        return Page();
    }

    public async Task<IActionResult> OnPostStartGame(){
        if(Game is null){
            Errors = "Game not found!";
            return Page();
        }

        var redir = await LoadUser();
        if(redir is not null) return redir;

        Game.State = Features.ImageGuessingGame.Domain.Game.GameState.InProgress;

        var setGameResult = await _mediator.Send(new SetGameProperties.Request(GameId, Game));
        if(setGameResult.IsFailed){
            Errors = "Failed to start game: "+setGameResult.Errors.First().Message;
            return Page();
        }

        return Page();
    }
}