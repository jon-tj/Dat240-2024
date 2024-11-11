using System.Data.Common;
using FluentResults;

using Microsoft.AspNetCore.Mvc.RazorPages;
using MediatR;
using Pictify.Features.Users.Data;
using Microsoft.AspNetCore.Mvc;
using Pictify.Features.Users.Application.Services;


namespace Pictify.Web.Pages;

public class RegisterModel : PageModel 
{
    private readonly IMediator _mediator;
    private readonly UserContext _db;
    public RegisterModel(IMediator mediator, UserContext db) {
        _mediator = mediator ?? throw new ArgumentNullException(nameof( mediator));
        _db = db ?? throw new System.ArgumentNullException(nameof(db));
    }

    public void OnGet() { }

    public async Task<IActionResult> OnPostRegisterUser(string username, string password, string email)
    {
        // Console.WriteLine($"Registering a new account: {username}, {password}, {email}");
        
        // Send the registration request to the handler
        var result = await _mediator.Send(new RegisterUser.Request(username, password, email));

        if (result.IsSuccess)
        {
            return RedirectToPage("Login");
        }

        // If registration fails, add the error message to ModelState
        ModelState.AddModelError(string.Empty, result.Errors.First().Message);
        return Page();
    }
}
