using FluentResults;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Pictify.Features.Images.Application;
using Pictify.Features.Images.Application.Services;
using Pictify.Features.Images.Data;

namespace Pictify.Web.Controllers;


[ApiController]  // Add this attribute
[Route("api/[controller]")]  // Change route to be more RESTful
public class Image(IMediator mediator, IConfiguration configuration, IWebHostEnvironment env, ImageContext db) : Controller
{
    private readonly string _imageBasePath = configuration["ImageBasePath"] 
                                             ?? throw new ArgumentNullException("ImageBasePath is not set in the configuration");
    
    [HttpGet("{imageId}/parts/{partsId}")]
    public async Task<IActionResult> GetImagePartById(Guid imageId, Guid partsId)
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
    
    [HttpGet("{imageId}/parts")]
    public async Task<Result<List<Guid>>> GetImagePartIds(Guid imageId)
    {
        Console.WriteLine($"GetAllImageParts called with imageFolder: {imageId}");
        var result = await mediator.Send(new GetFragmentIds.Request(imageId));
        if (!result.IsSuccess)
            return Result.Fail($"Could not find image with ID {imageId}");

        return Result.Ok(result.Value);
    }
    
    [HttpGet("get-choice-ids/{n?}")]
    public Result<string[]> GetImages(int n=3)
    {
        if(n>10) return Result.Fail("Greedy n");

        var images = db.Images.ToList();
        if (images.Count == 0)
            return Result.Fail("No images available");

        if (n > images.Count)
            n = images.Count;

        //TODO: dont shuffle the entire database bruh
        var randomIds = images
            .OrderBy(_ => Guid.NewGuid()) // Shuffle the list randomly
            .Take(n) // Take `n` random images
            .Select(image => image.Id.ToString())
            .ToArray();

        return Result.Ok(randomIds);
    }
}