using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Pictify.Features.Users.Data;
using Pictify.Features.Users.Domain;
using Pictify.SharedKernel;

namespace Pictify.Features.Users.Application;

/// <summary>
/// Service for user registration.
/// </summary>
/// <remarks>
/// This service handles the user registration process. It validates the user’s input for the username, 
/// email, and password, checks for existing users, hashes the password, and saves the new user to the database.
/// </remarks>
public class Register
{
    public record Request(string Username, string Email, string Password) : IRequest<Result>;
    
    public class Handler : IRequestHandler<Request, Result>
    {
        private readonly UserContext _db;
        private readonly ILogger<Register> _logger;
        private readonly IEnumerable<IValidator<UnvalidatedUsername>> _usernameValidators;
        private readonly IEnumerable<IValidator<UnvalidatedPassword>> _passwordValidators;
        private readonly IEnumerable<IValidator<UnvalidatedEmail>> _emailValidators;
    
        public Handler(
            UserContext db, 
            IEnumerable<IValidator<UnvalidatedUsername>> usernameValidators, 
            IEnumerable<IValidator<UnvalidatedPassword>> passwordValidators,
            IEnumerable<IValidator<UnvalidatedEmail>> emailValidators,
            ILogger<Register> logger)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
            _usernameValidators = usernameValidators ?? throw new ArgumentNullException(nameof(usernameValidators));
            _passwordValidators = passwordValidators ?? throw new ArgumentNullException(nameof(passwordValidators));
            _emailValidators = emailValidators ?? throw new ArgumentNullException(nameof(emailValidators));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }
        
        
        public async Task<Result> Handle(Request request, CancellationToken cancellationToken)
        {
            var usernameResult = Username.Create(request.Username, _usernameValidators);
            var passwordResult = RawPassword.Create(request.Password, _passwordValidators);
            var emailResult = Email.Create(request.Email, _emailValidators);
            
            var result = Result.Merge(usernameResult, passwordResult, emailResult);
            if (result.IsFailed) return result;
            
            
            // Check if user already exists
            if (await _db.Users.AnyAsync(u => u.Username == usernameResult.Value, cancellationToken))
            {
                return Result.Fail("Username is already taken.");
            }
            
            HashedPassword hashedPassword;
            try
            {
                hashedPassword = HashedPassword.Create(passwordResult.Value);
            }
            catch
            {
                _logger.LogCritical("Could not hash password");
                return Result.Fail("Could not register user at this time, please try again later.");
            }
            
            var user = new User(usernameResult.Value, emailResult.Value, hashedPassword);
            
            _db.Users.Add(user);
            await _db.SaveChangesAsync(cancellationToken);
        
            return Result.Ok();
        }
    }
}