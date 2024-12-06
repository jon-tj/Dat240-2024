using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.Images.Data;
using Pictify.Features.Images.Domain;

namespace Pictify.Features.Images.Application.Services;

/// <summary>
/// Gets an image from the database with the specified id.
/// </summary>
public class GetImageById {
    public record Request(Guid ImageId) : IRequest<Result<Image>>;
    public class Handler(ImageContext db) : IRequestHandler<Request, Result<Image>> {
        private readonly ImageContext _db = db ?? throw new ArgumentNullException(nameof(db));
        public async Task<Result<Image>> Handle(Request request, CancellationToken cancellationToken)
        {
            if (_db.Images == null)
            {
                return Result.Fail("Image database is not available.");
            }

            Image? image = await _db.Images
                .Where(o => o.Id == request.ImageId)
                .SingleOrDefaultAsync(cancellationToken);

            if(image is null){
                return Result.Fail($"Could not find image {request.ImageId}");
            }
            
            return Result.Ok(image);
        }
    }
}
