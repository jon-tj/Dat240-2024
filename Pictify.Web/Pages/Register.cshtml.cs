using FluentResults;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using Pictify.Features.Users.Application;
using Pictify.Features.Users.Application.Services;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Pictify.Web.Pages
{
    public class RegisterModel : PageModel 
    {
        private readonly AuthService _authService;

        [BindProperty]
        [Required(ErrorMessage = "Username is required.")]
        public string Username { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Password is required.")]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters.")]
        [RegularExpression(@"^(?=.*[a-zA-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$", ErrorMessage = "Password must contain at least one letter, one number, and one special character.")]

        public string Password { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string Email { get; set; }

        public RegisterModel(AuthService authService)
        {
            _authService = authService ?? throw new ArgumentNullException(nameof(authService));
        }

        public IActionResult OnGet()
        {
            if (User.Identity.IsAuthenticated)
            {
    
                return RedirectToPage("Index"); // Redirect to Index page as an example
            }

            return Page(); // Show registration form if not logged in
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToPage("Index"); // Redirect to Index page as an example
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var result = await _authService.RegisterAsync(new RegisterUser.Request(Username, Password, Email));

            if (result.IsSuccess)
            {
                return RedirectToPage("Login");
            }

            ModelState.AddModelError(string.Empty, result.Errors.First().Message);
            return Page();
        }
    }
}
