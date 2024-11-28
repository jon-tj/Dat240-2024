using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.Images.Data;
using Pictify.Features.Images.Domain;

namespace Pictify.Features.Images.Application.Services;

public class GetImageById {
    public record Request(Guid imageId) : IRequest<Result<Image>>;
    public class Handler(ImageContext db) : IRequestHandler<Request, Result<Image>> {
        private readonly ImageContext _db = db ?? throw new ArgumentNullException(nameof(db));
        public async Task<Result<Image>> Handle(Request request, CancellationToken cancellationToken)
        {
            Image? image = await _db.Images
                .Where(o => o.Id == request.imageId)
                .SingleOrDefaultAsync(cancellationToken);

            if(image is null){
                return Result.Fail($"Could not find image {request.imageId}");
            }
            
            return Result.Ok(image);
        }
    }
}
