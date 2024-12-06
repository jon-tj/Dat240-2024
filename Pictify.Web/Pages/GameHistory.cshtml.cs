using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using Pictify.Features.ImageGuessingGame.Application;
using Pictify.Features.Users.Application;

namespace Pictify.Web.Pages;

/// <summary>
/// PageModel for the Game History page in the web application. 
/// This page allows users to view their recent games and handle authentication and error conditions.
/// </summary>
[Authorize]
public class GameHistory : PageModel
{
    private readonly ILogger<GameHistory> _logger;
    private readonly IMediator _mediator;

    public GameHistory(ILogger<GameHistory> logger, IMediator mediator)
    {
        _logger = logger;
        _mediator = mediator;
    }

    public GameDto[] RecentGames { get; set; } = [];
    public string Username { get; set; } = "";
    public Guid UserId { get; set; } = Guid.Empty;
    public bool IsUserAuthenticated => User?.Identity?.IsAuthenticated ?? false;
    public string Errors = string.Empty;

    private void LoadUserData()
    {
        Username = User.FindFirst(ClaimTypes.Name)?.Value!;
        var strUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value!;
        try
        {
            UserId = new Guid(strUserId);
        }
        catch (Exception)
        {
            _logger.LogError($"Invalid user id received on recent games page: {strUserId}");
        }
    }

    public async Task<IActionResult> OnGet()
    {
        if (!IsUserAuthenticated) return RedirectToPage("/Login");

        LoadUserData();
        _logger.LogInformation($"User {Username} accessed the Recent Games page");

        var userResult = await _mediator.Send(new GetUserById.Request(UserId));

        if (userResult.IsFailed)
        {
            Response.Cookies.Delete("JwtToken");
            return RedirectToPage("/login");
        }

        var recentGamesResult = await _mediator.Send(new GetRecentGames.Request(10));
        if (recentGamesResult.IsSuccess)
        {
            RecentGames = recentGamesResult.Value.ToArray();
        }
        else
        {
            Errors = "Failed to load recent games: " + recentGamesResult.Errors.First().Message;
            _logger.LogError(Errors);
        }

        return Page();
    }
}