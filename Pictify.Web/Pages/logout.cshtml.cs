using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace Pictify.Web.Pages
{
    public class LogoutModel : PageModel
    {
        private readonly ILogger<LogoutModel> _logger;

        public LogoutModel(ILogger<LogoutModel> logger)
        {
            _logger = logger;
        }
        public IActionResult OnPostLogout()
        {
            // Remove the JwtToken cookie to log out the user
            Response.Cookies.Delete("JwtToken");

            // Redirect to the Login page after logout
            return RedirectToPage("/Login");
        }
    }
}
