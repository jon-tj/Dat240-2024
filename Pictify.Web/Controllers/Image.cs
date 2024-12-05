using FluentResults;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Pictify.Features.Images.Application;
using Pictify.Features.Images.Application.Services;
using Pictify.Features.Images.Data;
using Pictify.Features.Images.Domain;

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
    
    [HttpGet("get-image-options/{n?}")]
    // Exposes GetRandomImages request
    public async Task<Result<ImageDto[]>> GetImages(int n=3)
        => await mediator.Send(new GetRandomImages.Request(n));

    [HttpPost("upload")]
    public async Task<IActionResult> UploadImage([FromForm] IFormFile imageUpload, [FromForm] string guessword, [FromForm] string shapesJson)
    {
        if (imageUpload == null || imageUpload.Length == 0)
        {
            return BadRequest("No image uploaded.");
        }

        shapesJson = string.IsNullOrEmpty(shapesJson) ? "[]" : shapesJson;

        // Call the service to handle the image upload logic
        var result = await mediator.Send(new ImageUpload.Request(imageUpload, guessword, shapesJson));
        
        if (result.IsSuccess)
        {
            return Ok(new { success = true, message = result });
        }
        
        return BadRequest(new { success = false, message = result.Errors.FirstOrDefault()?.Message ?? "Unknown error" });
    }

}