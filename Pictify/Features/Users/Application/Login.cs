using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Pictify.Features.Users.Application.Configuration;
using Pictify.Features.Users.Data;
using Pictify.Features.Users.Domain;
using Pictify.SharedKernel;

namespace Pictify.Features.Users.Application;

/// <summary>
/// Handles the login process for users, including user authentication and token generation.
/// </summary>
/// <remarks>
/// This service is responsible for authenticating a user based on their credentials. It verifies the username 
/// and password, and if valid, generates a JSON Web Token (JWT) for further authenticated requests. The class also
/// includes measures to prevent timing attacks during the login process.
/// </remarks>
public class Login 
{
    public record Request(string Username, string Password) : IRequest<Result<string>>;
    
    private const string InvalidLoginMessage = "Invalid username or password";
    
    public class Handler : IRequestHandler<Request, Result<string>>
    {
        private readonly UserContext _db;
        private readonly IEnumerable<IValidator<UnvalidatedUsername>> _usernameValidators;
        private readonly IEnumerable<IValidator<UnvalidatedPassword>> _passwordValidators;
        private readonly IJwtSettings _jwtSettings;
        private readonly ILogger<Login> _logger;
    
        public Handler(
            UserContext db, 
            IEnumerable<IValidator<UnvalidatedUsername>> usernameValidators, 
            IEnumerable<IValidator<UnvalidatedPassword>> passwordValidators,
            IJwtSettings jwtSettings,
            ILogger<Login> logger)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
            _usernameValidators = usernameValidators ?? throw new ArgumentNullException(nameof(usernameValidators));
            _passwordValidators = passwordValidators ?? throw new ArgumentNullException(nameof(passwordValidators));
            _jwtSettings = jwtSettings ?? throw new ArgumentNullException(nameof(jwtSettings));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }
        
        public async Task<Result<string>> Handle(Request request, CancellationToken cancellationToken)
        {
            var usernameResult = Username.Create(request.Username, _usernameValidators);
            var passwordResult = RawPassword.Create(request.Password, _passwordValidators);
            var results = Result.Merge(usernameResult, passwordResult);
            if (results.IsFailed)
                return await DelayAndReturnLoginFailure(cancellationToken);
            
            try
            {
                var sw = Stopwatch.StartNew();
                var username = usernameResult.Value;
                var user = await _db.Users
                    .Where(o => o.Username == username)
                    .SingleOrDefaultAsync(cancellationToken);
                
                var elapsed = sw.ElapsedMilliseconds;
                sw.Stop();

                if (elapsed > 500)
                {
                    _logger.LogWarning("Login query took {Elapsed}ms", elapsed);
                    #if !DEBUG
                        _logger.LogCritical("Serious error while fetching user. Consider investigating");
                    #else
                        _logger.LogWarning("Serious error while fetching user. Consider investigating");
                    #endif
                }

                if (user is null)
                {
                    // We do this to prevent timing attacks.
                    // BCrypt Verify should be constant time. So if the user is not found we stil do the verification
                    // To prvent the attacker from knowing if the user exists or not
                    // It is mentioned in the BCrypt.Net documentation on their github page
                    _logger.LogInformation("User was not found simulating password verification");
                    BCrypt.Net.BCrypt.Verify("a", "b");
                    return await DelayAndReturnLoginFailure(cancellationToken);
                }

                return user.HashedPassword.Verify(passwordResult.Value) switch
                {
                    true => Result.Ok(GenerateJwtToken(user)),
                    false => await DelayAndReturnLoginFailure(cancellationToken)
                };
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Unexpected error during login attempt");
                // Here we lie to the user. They shouldn't know we just had an unexpected error
                return await DelayAndReturnLoginFailure(cancellationToken);
            }
        }
        
        private async Task<Result<string>> DelayAndReturnLoginFailure(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Login failed. Delaying response");
            await Task.Delay(Random.Shared.Next(100, 500), cancellationToken);
            return Result.Fail(InvalidLoginMessage);
        }
        
        private string GenerateJwtToken(User user)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, user.Username.Value),
                new(ClaimTypes.NameIdentifier, user.Id.ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
            var token = new JwtSecurityToken(
                _jwtSettings.Issuer,
                _jwtSettings.Audience,
                claims,
                expires: DateTime.UtcNow.Add(_jwtSettings.ExpirationTime),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}