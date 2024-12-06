using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.Images.Data;

namespace Pictify.Features.Images.Application;

/// <summary>
/// Gets a selected number of random images from the database limited to 5 at most.
/// </summary>
public class GetRandomImages
{
    public record Request(int Count) : IRequest<Result<ImageDto[]>>;

    public class Handler(ImageContext db) : IRequestHandler<Request, Result<ImageDto[]>>
    {
        private readonly ImageContext _db = db ?? throw new ArgumentNullException(nameof(db));

        public async Task<Result<ImageDto[]>> Handle(Request request, CancellationToken cancellationToken)
        {
            
            if(request.Count>5) return Result.Fail("Cannot get more than 5 images at once");

            var numImagesInDB = _db.Images?.Count() ?? 0;
            if (numImagesInDB == 0)
                return Result.Fail("No images available");

            if (_db.Images == null)
                return Result.Fail("No images available");

            var result = await _db.Images
                .OrderBy(x => EF.Functions.Random())
                .Take(Math.Min(request.Count, numImagesInDB))
                .Select(x => new ImageDto(){Id=x.Id, Label=x.Label})
                .ToArrayAsync(cancellationToken);

            return Result.Ok(result);
        }
    }
}