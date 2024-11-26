using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.Images.Data;
using Pictify.Features.Images.Domain;
using Microsoft.AspNetCore.Hosting;

namespace Pictify.Features.Images.Application.Services;

public class GetImageFragments
{
    public record Request(Guid imageId) : IRequest<Result<List<string>>>;

    public class Handler : IRequestHandler<Request, Result<List<string>>>
    {
        private readonly ImageContext _db;
        private readonly IWebHostEnvironment _environment;

        public Handler(ImageContext db, IWebHostEnvironment environment)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
            _environment = environment;
        }

        public async Task<Result<List<string>>> Handle(Request request, CancellationToken cancellationToken)
        {
            // First, get the image by its ID
            var image = await _db.Images
                .Where(o => o.Id == request.imageId)
                .SingleOrDefaultAsync(cancellationToken);

            if (image == null)
            {
                return Result.Fail($"Could not find image with ID {request.imageId}");
            }

            // Get the path to the image fragments
            var imagePath = Path.Combine(_environment.WebRootPath, "Images", image.ImageFolder);
            
            // Retrieve all image fragments in the folder
            var fragments = Directory.GetFiles(imagePath, "*.png")
                .Select(f => $"/Images/{image.ImageFolder}/{Path.GetFileName(f)}")
                .ToList();

            return Result.Ok(fragments);
        }
    }
}
