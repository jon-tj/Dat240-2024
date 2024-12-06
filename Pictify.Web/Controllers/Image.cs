using FluentResults;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Pictify.Features.Images.Application;

namespace Pictify.Web.Controllers;


[ApiController]  // Add this attribute
[Route("api/[controller]")]  // Change route to be more RESTful
public class Image(IMediator mediator, IConfiguration configuration, IWebHostEnvironment env) : Controller
{
    private readonly string _imageBasePath = configuration["ImageBasePath"] 
                                             ?? throw new ArgumentNullException("ImageBasePath is not set in the configuration");
    
    /// <summary>
    /// Retrieves an image part (fragment) by its image and part IDs.
    /// </summary>
    /// <param name="imageId">The ID of the image.</param>
    /// <param name="partsId">The ID of the part of the image.</param>
    /// <returns>An image fragment in PNG format if found; otherwise, returns a 404 Not Found response.</returns>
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
    
    /// <summary>
    /// Retrieves all part IDs for a given image by its image ID.
    /// </summary>
    /// <param name="imageId">The ID of the image.</param>
    /// <returns>A list of part IDs for the image if found; otherwise, returns a failure response.</returns>
    [HttpGet("{imageId}/parts")]
    public async Task<Result<List<Guid>>> GetImagePartIds(Guid imageId)
    {
        Console.WriteLine($"GetAllImageParts called with imageFolder: {imageId}");
        var result = await mediator.Send(new GetImagePartIds.Request(imageId));
        if (!result.IsSuccess)
            return Result.Fail($"Could not find image with ID {imageId}");

        return Result.Ok(result.Value);
    }
    
     /// <summary>
    /// Retrieves a list of random images.
    /// </summary>
    /// <param name="n">The number of images to retrieve. Defaults to 3 if not specified.</param>
    /// <returns>A list of random images as an array of <see cref="ImageDto"/> objects.</returns>
    [HttpGet("get-image-options/{n?}")]
    // Exposes GetRandomImages request
    public async Task<Result<ImageDto[]>> GetImages(int n=3)
        => await mediator.Send(new GetRandomImages.Request(n));

    /// <summary>
    /// Handles the uploading of an image with associated guessword and shapes information.
    /// </summary>
    /// <param name="imageUpload">The image file to be uploaded.</param>
    /// <param name="guessword">The guessword associated with the image.</param>
    /// <param name="shapesJson">The JSON representation of shapes in the image (optional).</param>
    /// <returns>A result containing the uploaded image details if successful; otherwise, an error message.</returns>
    [HttpPost("upload")]
    public async Task<Result<ImageDto>> UploadImage([FromForm] IFormFile imageUpload, [FromForm] string guessword, [FromForm] string shapesJson)
    {
        if (imageUpload == null || imageUpload.Length == 0)
        {
            return  Result.Fail("No image uploaded.");
        }

        shapesJson = string.IsNullOrEmpty(shapesJson) ? "[]" : shapesJson;

        // Call the service to handle the image upload logic
        return await mediator.Send(new ImageUpload.Request(imageUpload, guessword, shapesJson));
    }

}