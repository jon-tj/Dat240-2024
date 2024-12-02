using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Pictify.Features.Users.Application.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pictify.Features.Users.Application;

namespace Pictify.Web.Pages
{
        public class LoginModel : PageModel
        {
            private readonly AuthService _authService;
            private readonly ILogger<LoginModel> _logger;

            [BindProperty]
            public required string Username { get; set; }

            [BindProperty]
            public required string Password { get; set; }

            public LoginModel(AuthService authService, ILogger<LoginModel> logger)
            {
                _authService = authService ?? throw new ArgumentNullException(nameof(authService));
                _logger = logger;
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
                var request = new UserLogin { UserName = Username, Password = Password };
                Console.WriteLine($"trying to log in user: {Username}");
                var token = await _authService.LoginAsync(request);
                Console.WriteLine($"token generated: {token}");

                if (string.IsNullOrEmpty(token))
                {
                    ModelState.AddModelError(string.Empty, "Invalid username or password.");
                    return Page();
                }

                // Store token in a cookie
                Response.Cookies.Append("JwtToken", token, new Microsoft.AspNetCore.Http.CookieOptions { HttpOnly = true });// prevent XSS no jss
                Console.WriteLine("Login successful");

                return RedirectToPage("Index");
            }
        } 
}