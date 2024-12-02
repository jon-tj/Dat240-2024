using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc;
using Pictify.Features.Users.Application.Services;
using Pictify.Features.ImageGuessingGame.Domain;
using MediatR;
using Pictify.Features.ImageGuessingGame.Application;

namespace Pictify.Web.Pages
{
    [Authorize]
    public class IndexModel(ILogger<IndexModel> logger, IMediator mediator) : PageModel
    {
        IMediator _mediator = mediator;
        // Property to check if the user is authenticated
        public required string Username { get; set; }
        public required string UserId { get; set; }
        public Game[] AvailableGames = [];
        public bool IsUserAuthenticated => User?.Identity?.IsAuthenticated ?? false;
        public async Task<IActionResult> OnGet()
        {
            if (!IsUserAuthenticated)
            {
                return RedirectToPage("/Login");
            }

            // Get user information from claims
            Username = User.FindFirst(ClaimTypes.Name)?.Value ?? "Unknown User";
            UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

            logger.LogInformation($"User {Username} accessed the Index page");

            var getGamesResult = await _mediator.Send(new GetGamesByState.Request(Game.GameState.Ready));
            if(getGamesResult.IsSuccess)
                AvailableGames = getGamesResult.Value;

            return Page();
        }
    }
}
