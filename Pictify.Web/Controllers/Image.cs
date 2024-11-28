using MediatR;
using Microsoft.AspNetCore.Mvc;
using Pictify.Features.Images.Application;
using Pictify.Features.Images.Application.Services;

namespace Pictify.Web.Controllers;


[ApiController]  // Add this attribute
[Route("api/[controller]")]  // Change route to be more RESTful
public class Image(IMediator mediator, IConfiguration configuration, IWebHostEnvironment env) : Controller
{
    private readonly string _imageBasePath = configuration["ImageBasePath"] 
                                             ?? throw new ArgumentNullException("ImageBasePath is not set in the configuration");
    
    // GET
    [HttpGet("{imageId}/parts/{partsId}")]
    public async Task<IActionResult> GetImage(Guid imageId, Guid partsId)
    {
        var result = await mediator.Send(new GetImagePath.Request(imageId, partsId));
        if (!result.IsSuccess)
        {
            return NotFound();
        }
        
        var folderName = result.Value.ImageName;
        var fragmentPath = result.Value.FilePath;
        var contentRoot = env.ContentRootPath;
        var fullPath = Path.Combine(contentRoot, _imageBasePath, folderName, fragmentPath);
        if (!System.IO.File.Exists(fullPath))
        {
            return NotFound($"Could not find fragment at {fullPath}");
        }
        
        return PhysicalFile(fullPath, "image/png");
    }
}