using Pictify.Features.Users.Application.Configuration;

namespace Pictify.Web.Config;

public class JwtSettings : IJwtSettings
{
    public string Key { get; }
    public string Issuer { get; }
    public string Audience { get; }
    public TimeSpan ExpirationTime { get; }

    public JwtSettings(IConfiguration configuration, IWebHostEnvironment env)
    {
#if DEBUG
        if (env.IsDevelopment())
        {
            Key = configuration["Jwt:Key"] ?? 
                  throw new InvalidOperationException("JWT:Key not configured in development");
            Issuer = configuration["Jwt:Issuer"] ?? "PictifyDev";
            Audience = configuration["Jwt:Audience"] ?? "PictifyClientDev";
            ExpirationTime = TimeSpan.FromHours(
                int.Parse(configuration["Jwt:ExpirationHours"] ?? "24"));
            return;
        }
#endif
        Key = Environment.GetEnvironmentVariable("JWT_KEY") ?? 
              throw new InvalidOperationException("JWT_KEY environment variable is not set");
        Issuer = Environment.GetEnvironmentVariable("JWT_ISSUER") ?? "Pictify";
        Audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE") ?? "PictifyClient";
        ExpirationTime = TimeSpan.FromHours(
            int.Parse(Environment.GetEnvironmentVariable("JWT_EXPIRATION_HOURS") ?? "24"));
    }
}