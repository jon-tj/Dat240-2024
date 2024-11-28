using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc;
using Pictify.Features.Users.Application.Services;

namespace Pictify.Web.Pages;

    [Authorize]
    public class IndexModel(AuthService authService, ILogger<IndexModel> logger) : PageModel
    {
        
        // Property to check if the user is authenticated
        public string Username { get; set; }
        public string UserId { get; set; }
        public bool IsUserAuthenticated => User?.Identity?.IsAuthenticated ?? false;
        public IActionResult OnGet()
        {
            if (User.Identity?.IsAuthenticated == false)
            {
                return RedirectToPage("/Login");
            }

            // Get user information from claims
            Username = User.FindFirst(ClaimTypes.Name)?.Value;
            UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            logger.LogInformation($"User {Username} accessed the Index page");

            return Page();
        }
    }

