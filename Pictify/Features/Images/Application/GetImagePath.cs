using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.Images.Data;

namespace Pictify.Features.Images.Application;

/// <summary>
/// Gets the path of an image fragment with the specified image id and fragment id.
/// </summary>
public class GetImagePath
{
    public record Request(Guid ImageId, Guid FragmentId) : IRequest<Result<(string FilePath, string ImageName)>>;
    
    public class Handler(ImageContext db) : IRequestHandler<Request, Result<(string, string)>> 
    {
        private readonly ImageContext _db = db ?? throw new ArgumentNullException(nameof(db));
        public async Task<Result<(string,string)>> Handle(Request request, CancellationToken cancellationToken)
        {
            if (db.Images == null)
            {
                return Result.Fail<(string, string)>("Images collection is null");
            }
            var result = await db.Images
                .Where(i => i.Id == request.ImageId)
                .Include(i => i.ImageParts)
                .Select(i => new
                {
                    ImageName = i.ImageFolder,
                    FilePath = i.ImageParts.FirstOrDefault(f => f.Id == request.FragmentId)
                })
                .SingleOrDefaultAsync(cancellationToken);
            if (result is null || result.FilePath is null)
            {
                return Result.Fail<(string, string)>($"Could not find image with ID {request.ImageId}");
            }
            return Result.Ok((result.FilePath.FilePath, result.ImageName));
        }
    }
}