using FluentResults;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Pictify.Features.Users.Application;
using Pictify.Features.Users.Application.Services;

namespace Pictify.Web.Controllers;


[ApiController]  // Add this attribute
[Route("api/[controller]")]  // Change route to be more RESTful
public class User(IMediator mediator) : Controller
{
    [HttpGet("{userId}")]
    public async Task<Result<string>> GetUserName(Guid userId)
    {
        var result = await mediator.Send(new GetUserById.Request(userId));
        if (!result.IsSuccess)
            return Result.Fail("Not found");
        return Result.Ok(result.Value.Username);
    }
}