
/*
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.Users.Data;
using Pictify.Features.Users.Domain;

namespace Pictify.Features.Users.Application.Services;

public class GetUserByName {
    public record Request(string Name) : IRequest<User>;
    public class Handler(UserContext db) : IRequestHandler<Request, User> {
        private readonly UserContext _db = db ?? throw new ArgumentNullException(nameof(db));
        public async Task<User?> Handle(Request request, CancellationToken cancellationToken) {
            return await _db.Users
                .Where(o => o.Name == request.Name)
                .SingleOrDefaultAsync(cancellationToken);
        }
    }
}
*/