using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using Pictify.Features.Images.Data;
using Pictify.Features.Images.Domain;

namespace Pictify.Features.Images.Application.Services;

public class GetAllFragments {
    public record Request(Guid ImageId) : IRequest<Result<List<Base64Fragment>>>;

    public record Base64Fragment(string FileName, string Base64Data);

    public class Handler(
        ImageContext db, 
        IWebHostEnvironment environment) 
        : IRequestHandler<Request, Result<List<Base64Fragment>>>
    {
        private readonly ImageContext _db = db ?? throw new ArgumentNullException(nameof(db));
        private readonly IWebHostEnvironment _environment = environment ?? throw new ArgumentNullException(nameof(environment));

        public async Task<Result<List<Base64Fragment>>> Handle(Request request, CancellationToken cancellationToken)
        {
            // First, find the image in the database
            Image? image = await _db.Images
                .Where(o => o.Id == request.ImageId)
                .SingleOrDefaultAsync(cancellationToken);

            if(image is null){
                return Result.Fail($"Could not find image {request.ImageId}");
            }

            // Construct the path to the image fragments folder
            string imageFolderPath = Path.Combine(
                _environment.ContentRootPath, 
                "db/images", 
                image.ImageFolder.ToString()
            );

            // Check if the folder exists
            if (!Directory.Exists(imageFolderPath))
            {
                return Result.Fail($"Image fragments folder not found for image {request.ImageId}");
            }

            // Get all image fragment paths, sorted numerically
            var fragmentPaths = Directory.GetFiles(imageFolderPath, "*.png")
                .OrderBy(f => int.Parse(Path.GetFileNameWithoutExtension(f)))
                .ToList();

            // Convert fragments to base64
            var fragmentBase64 = fragmentPaths
                .Select(path => new Base64Fragment(
                    FileName: Path.GetFileName(path),
                    Base64Data: Convert.ToBase64String(File.ReadAllBytes(path))
                ))
                .ToList();

            return Result.Ok(fragmentBase64);
        }
    }
}