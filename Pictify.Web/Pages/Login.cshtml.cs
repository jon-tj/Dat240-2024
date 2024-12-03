using Microsoft.AspNetCore.Mvc;
using Pictify.Features.Users.Application.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pictify.Features.Users.Application;
using Pictify.Features.Users.Application.Configuration;
using Pictify.Web.Config;

namespace Pictify.Web.Pages;
public class LoginModel : PageModel
{
    private readonly AuthService _authService;
    private readonly ILogger<LoginModel> _logger;
    private readonly IJwtSettings _jwtSettings;

    [BindProperty]
    public required string Username { get; set; }

    [BindProperty]
    public required string Password { get; set; }

    public LoginModel(AuthService authService, ILogger<LoginModel> logger, IJwtSettings jwtSettings)
    {
        _authService = authService ?? throw new ArgumentNullException(nameof(authService));
        _logger = logger;
        _jwtSettings = jwtSettings;
    }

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

            var request = new UserLogin(Username, Password);
            var loginResult = await _authService.LoginAsync(request);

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
                MaxAge = _jwtSettings.ExpirationTime
            });

            return RedirectToPage("/Index");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during login attempt");
            ModelState.AddModelError(string.Empty, "An unexpected error occurred. Please try again later.");
            return Page();
        }
    }
} 