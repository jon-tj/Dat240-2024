using FluentResults;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using System.Text.Json;
using Pictify.Features.Images.Application.Services;

namespace Pictify.Features.Images.Application;

/// <summary>
/// Handles the upload of images, processes them into parts, and saves them in the file system and database.
/// </summary>
/// <remarks>
/// This service allows users to upload an image along with associated metadata, such as a guessword and shape definitions. 
/// The uploaded image is sliced into parts either automatically or based on provided shape coordinates, and these parts 
/// are then saved for use in the application.
/// </remarks>
public class ImageUpload
{
    public record Request(IFormFile ImageUpload, string Guessword, string ShapesJson) : IRequest<Result<ImageDto>>;
    public class Handler : IRequestHandler<Request, Result<ImageDto>>
    {
        private readonly IHostEnvironment _hostEnvironment;
        private readonly ImageUserUpload _imageUserUpload;

        public Handler(IHostEnvironment hostEnvironment, ImageUserUpload imageUserUpload)
        {
            _hostEnvironment = hostEnvironment ?? throw new ArgumentNullException(nameof(hostEnvironment));
            _imageUserUpload = imageUserUpload ?? throw new ArgumentNullException(nameof(imageUserUpload));
        }

        public async Task<Result<ImageDto>> Handle(Request request, CancellationToken cancellationToken)
        {
            if (request.ImageUpload == null || request.ImageUpload.Length == 0)
            {
                return Result.Fail("Image is required.");
            }

            using var image = await Image.LoadAsync(request.ImageUpload.OpenReadStream(), cancellationToken);

            var shapes = JsonSerializer.Deserialize<List<Shapes>>(request.ShapesJson);

            var imageParts = new List<Image<Rgba32>>();
            if (shapes?.Count > 0)
            {
                imageParts = SliceImageManually(image, shapes);
            }
            else
            {
                imageParts = SliceImageAutomatically(image);
            }

            // Save images in file system, and save image label mapping in db
            var guessWord = request.Guessword;

            var imageDto = await _imageUserUpload.SaveImagePartsAsync(imageParts, guessWord);

            return Result.Ok(imageDto);
        }

        private static List<Image<Rgba32>> SliceImageAutomatically(Image image)
        {
            var width = image.Width;
            var height = image.Height;

            var numberOfImageParts = new Random().Next(30, 51);
            int columns = (int)Math.Ceiling(Math.Sqrt(numberOfImageParts));
            int rows = (int)Math.Ceiling((double)numberOfImageParts / columns);

            int imagePartWidth = width / columns;
            int imagePartHeight = height / rows;

            var imageImageParts = new List<Image<Rgba32>>();

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    var partX = j * imagePartWidth;
                    var partY = i * imagePartHeight;
                    var cropArea = new Rectangle(partX, partY, imagePartWidth, imagePartHeight);
                    var partImage = new Image<Rgba32>(width, height, Color.Transparent);

                    partImage.Mutate(ctx =>
                    {
                        ctx.DrawImage(image.Clone(img => img.Crop(cropArea)), new Point(partX, partY), 1f);
                    });

                    imageImageParts.Add(partImage);
                }
            }

            return imageImageParts;
        }

        private static List<Image<Rgba32>> SliceImageManually(Image image, List<Shapes> shapes)
        {
            // Shapes
            // [
            //     {
            //         "leftmostcorner": [
            //             { "X": 0, "Y": 0, "Width": 1 },
            //             { "X": 10, "Y": 0, "Width": 35 },
            //             { "X": 10, "Y": 10, "Width": 20 },
            //             { "X": 0, "Y": 10, "Width": 10 }
            //         ]
            //     },..
            // ];

            var width = image.Width;
            var height = image.Height;
            var imageImageParts = new List<Image<Rgba32>>();
            var excludeImageParts = new Image<Rgba32>(width, height, Color.Transparent);
            foreach (var shape in shapes)
            {
                var partImage = new Image<Rgba32>(width, height, Color.Transparent);
                foreach (var corner in shape.LeftmostCorners) {
                    var cropArea = new Rectangle(corner.X, corner.Y, corner.Width, 1);

                    partImage.Mutate(ctx => 
                    {
                        ctx.DrawImage(image.Clone(img => img.Crop(cropArea)), new Point(corner.X, corner.Y), 1f);
                    });

                    excludeImageParts.Mutate(ctx => 
                    {
                        ctx.Fill(Color.White, cropArea);
                    });
                
                }                
                imageImageParts.Add(partImage);
            }

            // var remainingImage = image.Clone(); // doesnt work
            var remainingImage = new Image<Rgba32>(width, height, Color.Transparent);
            remainingImage.Mutate(ctx =>
            {
                ctx.DrawImage(image.Clone(img => img.Crop(new Rectangle(0, 0, width, height))), new Point(0, 0), 1f);
            });

            // Remove the shape from the remainingImage by making those pixels transparent
            // this could be done in the for loop above, but we're low on time.
            excludeImageParts.Mutate(ctx =>
            {
                for (int y = 0; y < excludeImageParts.Height; y++)
                {
                    for (int x = 0; x < excludeImageParts.Width; x++)
                    {
                        if (excludeImageParts[x, y].Equals(Color.White)) {
                            remainingImage[x, y] = Color.Transparent;
                        }
                    }
                }
            });
            imageImageParts.Add(remainingImage);
            
            return imageImageParts;
        }
    }
}
