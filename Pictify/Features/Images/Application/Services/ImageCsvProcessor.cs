using Microsoft.Extensions.Configuration;
using Pictify.Features.Images.Data;
using Pictify.Features.Images.Domain;

namespace Pictify.Features.Images.Application.Services;

/// <summary>
/// Processes a CSV file containing image data and populates the database with image and label mappings.
/// </summary>
/// <remarks>
/// This service reads label and image mappings from CSV files, validates the existence of image directories,
/// and constructs image entities with associated image parts. The processed data is stored in the database.
/// </remarks>
public class ImageCsvProcessor(ImageContext context, IConfiguration configuration) : IImageCsvProcessor
{
    private readonly string _imageBasePath = configuration["ImageBasePath"] 
                                             ?? throw new ArgumentNullException("ImageBasePath is not set in the configuration");

    private static Dictionary<int, string> LoadLabelMapping(string labelMappingFile)
    {
        return File.ReadAllLines(labelMappingFile)
            .Select(line => line.Split(' '))
            .Where(parts => parts.Length == 2)
            .ToDictionary(parts => int.Parse(parts[0]), parts => parts[1]);
    }

    private static Dictionary<string, int> LoadImageMapping(string imageMappingFile)
    {
        return File.ReadAllLines(imageMappingFile)
            .Select(line => line.Split(' '))
            .Where(parts => parts.Length == 2)
            .ToDictionary(parts => parts[0], parts => int.Parse(parts[1]));
    }
    
    public async Task ProcessCsvAsync(string labelMappingPath, string imageMappingPath)
    {
        if (!Directory.Exists(_imageBasePath))
            throw new DirectoryNotFoundException($"Image base path {_imageBasePath} does not exist");
        
        
        var labelMapping = LoadLabelMapping(labelMappingPath);
        var imageMapping = LoadImageMapping(imageMappingPath);

       
        var images = imageMapping
            .Where(kvp => labelMapping.ContainsKey(kvp.Value))
            // Check if the image folder exists
            .Where(kvp => Directory.Exists(Path.Combine(_imageBasePath, kvp.Key)))
            .Select(kvp => new Image(labelMapping[kvp.Value], kvp.Key))
            .ToList();
        
        if (images.Count == 0)
            Console.WriteLine("Warning: ImageCsvProcessor called but no suitable images where found");
        
        foreach (var image in images)
        {
            context?.Images?.Add(image);
            var imageParts = Directory.EnumerateFiles(Path.Combine(_imageBasePath, image.ImageFolder))
                .Select(Path.GetFileName)
                .ToList();

            foreach (var imagePart in imageParts)
            {
                image.AddImagePart(imagePart);
            }
        }
        
        if (context != null)
        {
            await context.SaveChangesAsync();
        }
    }
}