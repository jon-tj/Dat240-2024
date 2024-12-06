using Microsoft.Extensions.Configuration;
using Pictify.Features.Images.Data;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace Pictify.Features.Images.Application.Services;

/// <summary>
/// Service for uploading images to the database.
/// </summary>
public class ImageUserUpload(ImageContext context, IConfiguration configuration)
{
    private readonly ImageContext _context = context;
    private readonly string _imageBasePath = configuration["ImageBasePath"] 
                                             ?? throw new ArgumentNullException("ImageBasePath is not set in the configuration");

    public async Task<ImageDto> SaveImagePartsAsync(IEnumerable<Image<Rgba32>> imageParts, string guessWord)
    {

        // Unique upload folder path
        Guid folderName = Guid.NewGuid();
        string uploadsFolder = Path.Combine(_imageBasePath, "_user" + folderName);
        Directory.CreateDirectory(uploadsFolder);

        // Create a new image entry in the database
        var image = new Domain.Image(guessWord, "_user"+folderName.ToString());
        if (_context == null)
        {
            throw new InvalidOperationException("ImageContext is not initialized.");
        }
        if (_context.Images == null)
        {
            throw new InvalidOperationException("ImageContext.Images is not initialized.");
        }
        _context.Images.Add(image);

        // Save each segment to the uploads folder and create ImagePart records
        int i = 0;
        foreach (var imagePart in imageParts)
        {
            string filePath = Path.Combine(uploadsFolder, $"{i}.png");
            await imagePart.SaveAsync(filePath);

            // Add the saved file as an ImagePart in the database
            image.AddImagePart($"{i}.png");
            i++;
        }

        // Save changes to the database
        await _context.SaveChangesAsync();

        return new(image);
    }
}
