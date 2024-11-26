using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Pictify.Features.Users.Domain;
using FluentResults;
using Pictify.Features.Users.Application.Services;
using Microsoft.Extensions.Logging;
namespace Pictify.Features.Users.Application;

public class AuthService
{
    private readonly IConfiguration _configuration;
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;

    private readonly ILogger<AuthService> _logger;

    public AuthService(IConfiguration configuration, UserManager<User> userManager, SignInManager<User> signInManager, ILogger<AuthService> logger)
    {
        _configuration = configuration;
        _userManager = userManager;
        _signInManager = signInManager;
        _logger = logger;
    }

    // Register a user
    public async Task<Result> RegisterAsync(RegisterUser.Request request)
    {
        var user = new User(request.Username, request.Password, request.Email);
        var result = await _userManager.CreateAsync(user, request.Password);
        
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
        if (user == null) return null;

        var result = await _signInManager.PasswordSignInAsync(user, request.Password, false, false);
        if (!result.Succeeded) return null;

        return GenerateJwtToken(user);
    }

    // Generate JWT token
    private string GenerateJwtToken(User user)
    {
        
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.UserName),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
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
