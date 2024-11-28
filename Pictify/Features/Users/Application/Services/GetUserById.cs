
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.Users.Data;
using Pictify.Features.Users.Domain;

namespace Pictify.Features.Users.Application.Services;

public class GetUserById {
    public record Request(Guid Id) : IRequest<Result<UserDto>>;
    public class Handler(UserContext db) : IRequestHandler<Request, Result<UserDto>> 
    {
        private readonly UserContext _db = db ?? throw new ArgumentNullException(nameof(db));
        public async Task<Result<UserDto>> Handle(Request request, CancellationToken cancellationToken) {
            User? res = await _db.Users
                .Where(o => o.Id == request.Id)
                .SingleOrDefaultAsync(cancellationToken);

            if(res is null) return Result.Fail($"User {request.Id} not found!");
            return Result.Ok(new UserDto(res));

        }
    }
}
