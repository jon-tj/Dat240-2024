
using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pictify.Features.Users.Data;

namespace Pictify.Web.Pages;


[Authorize]
public class singlePlayerModel : PageModel {
    
    [BindProperty(SupportsGet = true)]
    public string? Id { get; set; }

    private readonly ILogger<singlePlayerModel> _logger;
    public string userName="No user";
    public string userId="";

    private readonly IMediator _mediator;
    private readonly UserContext _db;
    public singlePlayerModel(ILogger<singlePlayerModel> logger, IMediator mediator, UserContext db) {
        _mediator = mediator ?? throw new ArgumentNullException(nameof( mediator));
        _db = db ?? throw new ArgumentNullException(nameof(db));
        _logger = logger;
    }
    public void LoadUserData(){
        userName = User.FindFirst(ClaimTypes.Name)?.Value!;
        userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value!;
    }

    public IActionResult OnGet()
    {
        if (!User?.Identity?.IsAuthenticated ?? false)
            return RedirectToPage("/Login");
        LoadUserData();
        
        return Page();
    }

}