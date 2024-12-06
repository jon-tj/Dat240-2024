using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.Images.Data;

namespace Pictify.Features.Images.Application;
public class GetImagePartIds
{
    public record Request(Guid ImageId) : IRequest<Result<List<Guid>>>;
    
    public class Handler(ImageContext db) : IRequestHandler<Request, Result<List<Guid>>>
    {
        private readonly ImageContext _db = db ?? throw new ArgumentNullException(nameof(db));
        public async Task<Result<List<Guid>>> Handle(Request request, CancellationToken cancellationToken)
        {
            if (_db.ImageParts == null)
                return Result.Fail<List<Guid>>("ImageParts is null");

            var imageParts = await _db.ImageParts
                .Where(part => part.ImageId == request.ImageId)
                .Select(part => part.Id)
                .ToListAsync(cancellationToken);

            if (!imageParts.Any())
                return Result.Fail<List<Guid>>($"No matching image parts found for image ID {request.ImageId}");

            return Result.Ok(imageParts);
        }
    }
}
