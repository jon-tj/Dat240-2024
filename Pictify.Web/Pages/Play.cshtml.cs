
using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pictify.Features.ImageGuessingGame.Application;
using Pictify.Features.Players.Application;
using Pictify.Features.Users.Application;

namespace Pictify.Web.Pages;

/// <summary>
/// PageModel for the Play page in the web application. 
/// This page allows users to interact with an ongoing game, ensuring the player is correctly assigned to the game and can start it.
/// </summary>
/// <remarks>
/// The <see cref="PlayModel"/> class handles user authentication, game loading, and starting the game.
/// It ensures that the player is in the correct game and handles game state transitions.
/// </remarks>
[Authorize]
public class PlayModel : PageModel {
    private readonly ILogger<PlayModel> _logger;
    
    // Since the endpoint is authorized, we will technically not get an error here :)
    public string UserName => User!.FindFirst(ClaimTypes.Name)?.Value!;
    public string UserId => User!.FindFirst(ClaimTypes.NameIdentifier)?.Value!;
    public Guid PlayerId=Guid.Empty;
    public string Errors="";
    public Guid GameId = Guid.Empty;
    [BindProperty]
    public GameDto? Game {get;set;}
    private readonly IMediator _mediator;
    public PlayModel(ILogger<PlayModel> logger, IMediator mediator) {
        _mediator = mediator ?? throw new ArgumentNullException(nameof( mediator));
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
        var getPlayerResult = await _mediator.Send(new GetPlayerByUserId.Request(getUserResult.Value.Id));
        if(getPlayerResult.IsFailed){
            _logger.LogInformation($"User {UserName} was not part of game! Redirected to index to join game properly.");
            return RedirectToPage("/index");
        }

        // Double check that the player is in the correct game
        if(getPlayerResult.Value == null || GameId != getPlayerResult.Value.GameId){
            _logger.LogInformation($"User {UserName} was not part of game! Redirected to index to join game properly.");
            return RedirectToPage("/index");
        }
        
        PlayerId = getPlayerResult.Value.Id;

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