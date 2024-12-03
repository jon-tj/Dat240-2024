using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.Images.Data;

namespace Pictify.Features.Images.Application;

public class GetImageIdsRandom
{
    public record Request(int Count) : IRequest<Result<List<Guid>>>;

    public class Handler(ImageContext db) : IRequestHandler<Request, Result<List<Guid>>>
    {
        private readonly ImageContext _db = db ?? throw new ArgumentNullException(nameof(db));

        public async Task<Result<List<Guid>>> Handle(Request request, CancellationToken cancellationToken)
        {
            var result = await _db.Images
                .OrderBy(x => EF.Functions.Random())
                .Take(request.Count)
                .Select(x => x.Id)
                .ToListAsync(cancellationToken);

            return Result.Ok(result);
        }
    }
}