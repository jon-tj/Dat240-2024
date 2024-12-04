using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.Images.Data;

namespace Pictify.Features.Images.Application;


/*
public class GetFragmentIds
{
    public record Request(Guid ImageId) : IRequest<Result<List<Guid>>>;
    
    public class Handler(ImageContext db) : IRequestHandler<Request, Result<List<Guid>>>
    {
        private readonly ImageContext _db = db ?? throw new ArgumentNullException(nameof(db));
        public async Task<Result<List<Guid>>> Handle(Request request, CancellationToken cancellationToken)
        {
            var result = await db.Images
                .Where(i => i.Id == request.ImageId)
                .Include(i => i.ImageParts)
                .Select(i => i.ImageParts.Select(f => f.Id).ToList())
                .SingleOrDefaultAsync(cancellationToken);
            
            if (result is null)
            {
                return Result.Fail<List<Guid>>($"Could not find image with ID {request.ImageId}");
            }
            return Result.Ok(result);
        }
    }
}*/




public class GetFragmentIds
{
    public record Request(Guid ImageId, List<Guid>? ImagePartIds = null) : IRequest<Result<List<Guid>>>;
    
    public class Handler(ImageContext db) : IRequestHandler<Request, Result<List<Guid>>>
    {
        private readonly ImageContext _db = db ?? throw new ArgumentNullException(nameof(db));
        public async Task<Result<List<Guid>>> Handle(Request request, CancellationToken cancellationToken)
        {
            IQueryable<Guid> query;

            // Check if specific ImagePartIds are provided
            if (request.ImagePartIds is not null && request.ImagePartIds.Count > 0)
            {
                // Fetch only the specified parts for the given image
                query = _db.ImageParts
                    .Where(part => part.ImageId == request.ImageId && request.ImagePartIds.Contains(part.Id))
                    .Select(part => part.Id);
            }
            else
            {
                // Fetch all parts for the given image
                query = _db.ImageParts
                    .Where(part => part.ImageId == request.ImageId)
                    .Select(part => part.Id);
            }

            // Execute query and retrieve the IDs
            var partIds = await query.ToListAsync(cancellationToken);

            // Validate result
            if (!partIds.Any())
            {
                return Result.Fail<List<Guid>>($"No matching image parts found for image ID {request.ImageId}");
            }

            return Result.Ok(partIds);
            
            /*
            // Fetch the image and include its parts
            var imagePartsQuery = _db.Images
                .Where(i => i.Id == request.ImageId)
                .SelectMany(i => i.ImageParts); // Flatten ImageParts from all matching images

            // Apply filtering based on ImagePartIds if provided
            if (request.ImagePartIds is not null && request.ImagePartIds.Count > 0)
            {
                imagePartsQuery = imagePartsQuery.Where(part => request.ImagePartIds.Contains(part.Id));
            }

            // Execute query and retrieve the IDs
            var partIds = await imagePartsQuery
                .Select(part => part.Id)
                .ToListAsync(cancellationToken);

            // Validate result
            if (partIds.Count == 0)
            {
                return Result.Fail<List<Guid>>($"No matching image parts found for image ID {request.ImageId}");
            }

            return Result.Ok(partIds);
            */
        }
    }
}
