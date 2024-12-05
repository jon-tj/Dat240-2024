using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Pictify.Web.Pages;

[Authorize]
public class GameSetup(IMediator mediator) : PageModel
{
    public void OnGet()
    {
        
    }

    public async Task<IActionResult> OnPostStartGame()
    {
        // TODO: Implement this method
        throw new System.NotImplementedException();
    }
}