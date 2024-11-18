
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Pictify.Web.Pages;

public class singlePlayerModel : PageModel {
    
    private readonly ILogger<ChatHubModel> _logger;

    public singlePlayerModel(ILogger<ChatHubModel> logger)
    {
        _logger = logger;
    }

    public void OnGet()
    {
    }

}