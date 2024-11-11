/*
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Pictify.Features.Users.Application;

public class AuthService
{
    private readonly IConfiguration _configuration;
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;

    public AuthService(IConfiguration configuration, UserManager<User> userManager, SignInManager<User> signInManager)
    {
        _configuration = configuration;
        _userManager = userManager;
        _signInManager = signInManager;
    }

    // Register a user
    public async Task<IdentityResult> RegisterAsync(UserRegister model)
    {
        var user = new User
        {
            UserName = model.UserName,
        };

        var result = await _userManager.CreateAsync(user, model.Password);
        return result;
    }

    // Login a user and return JWT
    public async Task<string> LoginAsync(UserLogin model)
    {
        var user = await _userManager.FindByNameAsync(model.UserName);
        if (user == null) return null;

        var result = await _signInManager.PasswordSignInAsync(user, model.Password, false, false);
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
*/