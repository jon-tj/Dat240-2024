using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.Images.Data;

namespace Pictify.Features.Images.Application;

public class GetImagePath
{
    public record Request(Guid imageId, Guid fragmentId) : IRequest<Result<(string FilePath, string ImageName)>>;
    
    public class Handler(ImageContext db) : IRequestHandler<Request, Result<(string, string)>> 
    {
        private readonly ImageContext _db = db ?? throw new ArgumentNullException(nameof(db));
        public async Task<Result<(string,string)>> Handle(Request request, CancellationToken cancellationToken)
        {
            var result = await db.Images
                .Where(i => i.Id == request.imageId)
                .Include(i => i.ImageParts)
                .Select(i => new
                {
                    ImageName = i.ImageFolder,
                    FilePath = i.ImageParts.FirstOrDefault(f => f.Id == request.fragmentId)
                })
                .SingleOrDefaultAsync(cancellationToken);
            if (result is null)
            {
                return Result.Fail<(string, string)>($"Could not find image with ID {request.imageId}");
            }
            return Result.Ok((result.FilePath.FilePath, result.ImageName));
        }
    }
}
