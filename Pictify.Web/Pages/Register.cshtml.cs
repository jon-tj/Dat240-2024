using FluentResults;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using Pictify.Features.Users.Application;
using Pictify.Features.Users.Application.Services;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Pictify.Web.Pages
{
    public class RegisterModel : PageModel 
    {
        private readonly AuthService _authService;

        [BindProperty]
        public string Username { get; set; }

        [BindProperty]
        public string Password { get; set; }

        [BindProperty]
        public string Email { get; set; }

        public RegisterModel(AuthService authService)
        {
            _authService = authService ?? throw new ArgumentNullException(nameof(authService));
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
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
