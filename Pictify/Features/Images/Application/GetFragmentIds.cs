using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.Images.Data;

namespace Pictify.Features.Images.Application;

public class GetFragmentIds
{
    public record Request(Guid imageId) : IRequest<Result<List<Guid>>>;
    
    public class Handler(ImageContext db) : IRequestHandler<Request, Result<List<Guid>>>
    {
        private readonly ImageContext _db = db ?? throw new ArgumentNullException(nameof(db));
        public async Task<Result<List<Guid>>> Handle(Request request, CancellationToken cancellationToken)
        {
            var result = await db.Images
                .Where(i => i.Id == request.imageId)
                .Include(i => i.ImageParts)
                .Select(i => i.ImageParts.Select(f => f.Id).ToList())
                .SingleOrDefaultAsync(cancellationToken);
            
            if (result is null)
            {
                return Result.Fail<List<Guid>>($"Could not find image with ID {request.imageId}");
            }
            return Result.Ok(result);
        }
    }
}