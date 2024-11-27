using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Pictify.Web.Pages;

public class ChatHubModel : PageModel
{
    private readonly ILogger<ChatHubModel> _logger;

    public ChatHubModel(ILogger<ChatHubModel> logger)
    {
        _logger = logger;
    }

    public void OnGet()
    {
    }
}
