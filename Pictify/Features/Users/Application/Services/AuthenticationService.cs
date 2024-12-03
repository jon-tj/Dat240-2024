using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FluentResults;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Pictify.Features.Users.Domain;
using Pictify.SharedKernel;

namespace Pictify.Features.Users.Application.Services;

public class UserRegisteredEvent : IDomainEvent
{
    public UserRegisteredEvent(Guid userId, string username)
    {
        UserId = userId;
        Username = username;
    }

    public Guid UserId { get; }
    public string Username { get; }
}

public class AuthService
{
    private readonly IConfiguration _configuration;
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly IMediator _mediator;

    private readonly ILogger<AuthService> _logger;

    public AuthService(IConfiguration configuration,
        UserManager<User> userManager, 
        SignInManager<User> signInManager, 
        ILogger<AuthService> logger, 
        IMediator mediator)
    {
        _configuration = configuration;
        _userManager = userManager;
        _signInManager = signInManager;
        _logger = logger;
        _mediator = mediator;
    }

    // Register a user
    public async Task<Result> RegisterAsync(RegisterUser.Request request)
    {
        var user = new User(request.Username, request.Password, request.Email);
        
        var result = await _userManager.CreateAsync(user, request.Password);
        var userRegisteredEvent = new UserRegisteredEvent(user.Id, request.Username);
        await _mediator.Publish(userRegisteredEvent);
        
        
        if (result.Succeeded)
        {   
            //display erros 
            return Result.Ok();
        }
        // If user creation failed, return the error
        return Result.Fail("Registration failed");
    }

    // Login a user and return JWT
    public async Task<string> LoginAsync(UserLogin request)
    {
        var user = await _userManager.FindByNameAsync(request.UserName); // Corrected to use UserName
        if (user == null) return "";

        var result = await _signInManager.PasswordSignInAsync(user, request.Password, false, false);
        if (!result.Succeeded) return "";

        return GenerateJwtToken(user);
    }

    // Generate JWT token
    private string GenerateJwtToken(User user)
    {
        if (string.IsNullOrEmpty(user.UserName)) 
        {
            throw new ArgumentException("UserName cannot be null or empty.");
        }

        if (user.Id == Guid.Empty) 
        {
            throw new ArgumentException("User ID cannot be null or empty.");
        }

        var claims = new List<Claim>
        {
            new (ClaimTypes.Name, user.UserName),
            new (ClaimTypes.NameIdentifier, user.Id.ToString())
        };

        var JWTkey = _configuration["Jwt:Key"];
        if (string.IsNullOrEmpty(JWTkey))
        {
            throw new ArgumentException("Missing JWTkey in config file");
        }
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JWTkey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            _configuration["Jwt:Issuer"],
            _configuration["Jwt:Audience"],
            claims,
            expires: DateTime.Now.AddDays(1),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
