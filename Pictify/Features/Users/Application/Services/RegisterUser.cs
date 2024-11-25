using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BCrypt.Net;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pictify.Features.Users.Data;
using Pictify.Features.Users.Domain;
using FluentResults; // For better result handling

namespace Pictify.Features.Users.Application.Services
{
    public class RegisterUser
    {
        public record Request(string Username, string Password, string Email) : IRequest<Result>;

      public class Handler : IRequestHandler<Request, Result>
        {
            private readonly UserContext _db;
            private readonly IMediator _mediator;

            public Handler(UserContext db, IMediator mediator)
            {
                _db = db ?? throw new ArgumentNullException(nameof(db));
                _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator)); // Initialize IMediator
            }

            public async Task<Result> Handle(Request request, CancellationToken cancellationToken)
            {
                // Check if the username already exists
                var existingUser = await _db.Users
                    .FirstOrDefaultAsync(u => u.UserName == request.Username, cancellationToken);

                if (existingUser != null)
                {
                    return Result.Fail("Username already exists");
                }

                // Create a new user (UserManager will handle password hashing)
                var user = new User(request.Username, request.Password, request.Email);

                // Add the user to the database
                _db.Users.Add(user);
                await _db.SaveChangesAsync(cancellationToken);
                await _mediator.Publish(user.DomainEvents, cancellationToken);
                user.ClearDomainEvents();

                return Result.Ok();
            }
        }

    }
}
