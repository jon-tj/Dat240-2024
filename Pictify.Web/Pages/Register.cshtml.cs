using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using MediatR;
using Pictify.Features.Users.Application;

namespace Pictify.Web.Pages
{
    public class RegisterModel(IMediator mediator) : PageModel
    {
        private readonly IMediator _mediator = mediator;
        
        
        [BindProperty]
        [Required(ErrorMessage = "Username is required.")]
        public string Username { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string Email { get; set; } = string.Empty;

        public IActionResult OnGet()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToPage("Index"); 
            }

            return Page(); 
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToPage("Index"); 
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }
            
            var register = new Register.Request(Username, Email, Password);
            var result = await _mediator.Send(register);

            if (result.IsSuccess)
            {
                return RedirectToPage("Login");
            }

            result.Errors.ForEach(e => ModelState.AddModelError(string.Empty, e.Message));
            
            return Page();
        }
    }
}