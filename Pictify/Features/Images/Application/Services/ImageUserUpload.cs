using Microsoft.Extensions.Hosting;
using Pictify.Features.Images.Data;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace Pictify.Features.Images.Application.Services;

public class ImageUserUpload
{
    private readonly ImageContext _context;
    private readonly IHostEnvironment _hostEnvironment;

    public ImageUserUpload(ImageContext context, IHostEnvironment hostEnvironment)
    {
        _context = context;
        _hostEnvironment = hostEnvironment;
    }

    public async Task SaveSegmentsAsync(IEnumerable<Image<Rgba32>> segments, string guessWord)
    {

        // Unique upload folder path
        Guid folderName = Guid.NewGuid();
        string uploadsFolder = Path.Combine(_hostEnvironment.ContentRootPath, "db", "images", "_user" + folderName);
        Directory.CreateDirectory(uploadsFolder);

        // Create a new image entry in the database
        var image = new Pictify.Features.Images.Domain.Image(guessWord, "_user"+folderName.ToString());
        _context.Images.Add(image);

        // Save each segment to the uploads folder and create ImagePart records
        int i = 0;
        foreach (var segment in segments)
        {
            string filePath = Path.Combine(uploadsFolder, $"{i++}.png");
            await segment.SaveAsync(filePath);

            // Add the saved file as an ImagePart in the database
            image.AddImagePart($"{i}.png");
        }

        // Save changes to the database
        await _context.SaveChangesAsync();
    }
}
