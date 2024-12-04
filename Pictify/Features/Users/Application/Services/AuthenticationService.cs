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

namespace Pictify.Features.Users.Application.Services;


public record Register(string Username, string Password, string Email) : IRequest<Result>;

public record UserLogin(string UserName, string Password) : IRequest<Result<string>>;

public class AuthService
{
    private readonly UserContext _context;
    private readonly ILogger<AuthService> _logger;
    private readonly IJwtSettings _jwtSettings;

    public AuthService(
        UserContext context,
        IJwtSettings jwtSettings,
        ILogger<AuthService> logger)
    {
        _context = context;
        _jwtSettings = jwtSettings;
        _logger = logger;
    }

    public async Task<Result> RegisterAsync(Register request)
    {
        if (await _context.Users.AnyAsync(u => u.Username == request.Username))
        {
            return Result.Fail("Username already exists");
        }

        if (await _context.Users.AnyAsync(u => u.Email == request.Email))
        {
            return Result.Fail("Email already exists");
        }

        var user = User.Create(request.Username, request.Password, request.Email);
        _context.Users.Add(user);
        
        await _context.SaveChangesAsync();
        return Result.Ok();
    }

    public async Task<Result<string>> LoginAsync(UserLogin request)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Username == request.UserName);

        if (user == null || !user.VerifyPassword(request.Password))
        {
            return Result.Fail<string>("Invalid username or password");
        }

        return Result.Ok(GenerateJwtToken(user));
    }

    private string GenerateJwtToken(User user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, user.Username),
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