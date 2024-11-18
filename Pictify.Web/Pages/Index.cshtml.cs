using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace Pictify.Web.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;

        // Property to check if the user is authenticated
        public bool IsUserAuthenticated { get; set; }

        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }

        // OnGet method to check if the user is logged in
        public void OnGet()
        {
            // Check if the user is authenticated and set the property
            IsUserAuthenticated = User.Identity.IsAuthenticated;
            Console.WriteLine("HIii----");

             var token = Request.Cookies["JwtToken"];
            IsUserAuthenticated = !string.IsNullOrEmpty(token);
            Console.WriteLine($"IsAuthenticated: {IsUserAuthenticated}");
        }
        // OnPostLogout method to handle logout
        public IActionResult OnPostLogout()
        {
            // Remove the JwtToken cookie to log out the user
            Response.Cookies.Delete("JwtToken");

            // Redirect to the login page after logout
            return RedirectToPage("/Login");
        }
    }
}

