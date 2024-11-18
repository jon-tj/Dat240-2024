using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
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

        public IActionResult OnGet()
        {
            // Check if the user is aut
            var token = Request.Cookies["JwtToken"];
            IsUserAuthenticated = !string.IsNullOrEmpty(token);
            Console.WriteLine($"IsAuthenticated: {IsUserAuthenticated}");

            if (!IsUserAuthenticated)
            {
                // Redirect to login page if not authenticated
                return RedirectToPage("/Login");
            }
            return Page();
        }
    }
}
