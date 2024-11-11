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

namespace Pictify.Features.Users.Application.Services;

public class RegisterUser
{
    public record Request(string Username, string Password, string Email) : IRequest<Result>;

    public class Handler : IRequestHandler<Request, Result>
    {
        private readonly UserContext _db;

        public Handler(UserContext db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
        }

        public async Task<Result> Handle(Request request, CancellationToken cancellationToken)
        {
            var existingUser = await _db.Users
                .FirstOrDefaultAsync(u => u.Username == request.Username, cancellationToken);

            if (existingUser != null)
            {
                return Result.Fail("Username already exists");
            }

            // Hash the password before saving (You may use a secure hash algorithm like BCrypt)
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            // Create a new user
            var user = new User(request.Username, passwordHash, request.Email);

            // Add the user to the database
            _db.Users.Add(user);
            await _db.SaveChangesAsync(cancellationToken);

            // Returning success message
            return Result.Ok();
        }
    }
}
