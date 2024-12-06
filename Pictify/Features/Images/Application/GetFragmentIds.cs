using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.Images.Data;

namespace Pictify.Features.Images.Application;

/// <summary>
/// Retrieves fragment IDs associated with a specific image.
/// </summary>
/// <remarks>
/// This feature supports fetching either all fragment IDs for an image or a specific subset based on provided identifiers. 
/// The operation is executed via a request handled by the <see cref="IRequestHandler{TRequest, TResponse}"/> implementation, 
/// and it interacts with the <see cref="ImageContext"/> to query the database.
/// </remarks>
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
                if (_db.ImageParts == null)
                {
                    return Result.Fail<List<Guid>>("ImageParts is null");
                }
                query = _db.ImageParts
                    .Where(part => part.ImageId == request.ImageId && request.ImagePartIds.Contains(part.Id))
                    .Select(part => part.Id);
            }
            else
            {
                // Fetch all parts for the given image
                if (_db.ImageParts == null)
                {
                    return Result.Fail<List<Guid>>("ImageParts is null");
                }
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
        }
    }
}
