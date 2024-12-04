using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc;
using Pictify.Features.Users.Application.Services;
using Pictify.Features.ImageGuessingGame.Domain;
using MediatR;
using Pictify.Features.ImageGuessingGame.Application;
using Microsoft.AspNetCore.Authentication;
using Pictify.Features.Users.Application;

namespace Pictify.Web.Pages
{
    [Authorize]
    public class IndexModel(ILogger<IndexModel> logger, IMediator mediator) : PageModel
    {
        IMediator _mediator = mediator;
        // Property to check if the user is authenticated
        public string Username { get; set; } = "";
        public Guid UserId { get; set; } = Guid.Empty;

        public string Errors = string.Empty;

        public UserDto? userDto;
        public GameDto[] AvailableGames = [];
        public bool IsUserAuthenticated => User?.Identity?.IsAuthenticated ?? false;
        public GameDto? UserActiveGame;
        
        public void LoadUserData(){
            // Get user information from claims
            Username = User.FindFirst(ClaimTypes.Name)?.Value!;
            var strUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value!;
            try{
                UserId = new Guid(strUserId);
            }
            catch(Exception){
                logger.LogError($"Invalid user id received on index: {strUserId}");
            }
        }
        public async Task<IActionResult> OnGet()
        {
            if (!IsUserAuthenticated)
            {
                return RedirectToPage("/Login");
            }

            LoadUserData();

            logger.LogInformation($"User {Username} accessed the Index page");

            var userResult = await _mediator.Send(new GetUserById.Request(UserId));
            
            // User was deleted? mayhaps so
            if(userResult.IsFailed){
                Response.Cookies.Delete("JwtToken");
                return RedirectToPage("/login");
            }else{
                userDto = userResult.Value;
            }

            var UserActiveGameId = userResult.Value.ActiveGameId;
            var gameResult = await _mediator.Send(new GetGameById.Request(UserActiveGameId));
            if(gameResult.IsSuccess)
                UserActiveGame = gameResult.Value;

            var getGamesResult = await _mediator.Send(new GetGamesByState.Request([Game.GameState.Ready,Game.GameState.InProgress]));
            if(getGamesResult.IsSuccess)
                AvailableGames = getGamesResult.Value;

            return Page();
        }

        public async Task<IActionResult> OnPostCreateGame(string gameName){
            var createGameResult = await _mediator.Send(new CreateGame.Request(name:gameName));
            if(createGameResult.IsFailed){
                Errors = "Failed to create game: "+createGameResult.Errors.First().Message;
                return Page();
            }
            logger.LogInformation($"Created game {createGameResult.Value.Id}");
            return await OnPostJoinGame(createGameResult.Value.Id);
        }
        
        public async Task<IActionResult> OnPostJoinGame(Guid gameId){
            LoadUserData();
            
            var userResult = await _mediator.Send(new GetUserById.Request(UserId));
            
            // User was deleted? mayhaps so
            if(userResult.IsFailed){
                Response.Cookies.Delete("JwtToken");
                return RedirectToPage("/login");
            }else{
                userDto = userResult.Value;
            }

            Console.WriteLine("Joined game");
            var addPlayerResult = await _mediator.Send(new AddUserToGame.Request(gameId,userDto));
            if(addPlayerResult.IsFailed){
                Errors = "Failed to join game: "+addPlayerResult.Errors.First().Message;
                logger.LogError(Errors);
                return Page();
            }
            logger.LogInformation($"{Username} joined game {gameId}");
            return RedirectToPage("/play");
        }
    }
}
