using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pictify.Features.Users.Application;
using Pictify.Features.Users.Application.Configuration;

namespace Pictify.Web.Pages;
public class LoginModel(ILogger<LoginModel> logger, IJwtSettings jwtSettings, IMediator mediator)
    : PageModel
{
    [BindProperty]
    public required string Username { get; set; }

    [BindProperty]
    public required string Password { get; set; }

    public void OnGet()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            Response.Redirect("/Index"); // Or another page as required
        }
    }

    public async Task<IActionResult> OnPostLoginUser()
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var request = new Login.Request(Username, Password);
            var loginResult = await mediator.Send(request);

            if (loginResult.IsFailed)
            {
                ModelState.AddModelError(string.Empty, "Invalid username or password");
                return Page();
            }
            
            Response.Cookies.Append("JwtToken", loginResult.Value, new CookieOptions 
            { 
                HttpOnly = true,
                // TODO - Set the secure flag. But we currently don't have HTTPS setup
                SameSite = SameSiteMode.Strict,
                MaxAge = jwtSettings.ExpirationTime
            });

            return RedirectToPage("/Index");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error during login attempt");
            ModelState.AddModelError(string.Empty, "An unexpected error occurred. Please try again later.");
            return Page();
        }
    }
} 